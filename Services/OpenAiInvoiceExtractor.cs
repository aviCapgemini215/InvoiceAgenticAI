using InvoiceAgenticAI.Agents;
using InvoiceAgenticAI.Models;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;

namespace InvoiceAgenticAI.Services
{
    public class OpenAiInvoiceExtractor
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;

        public OpenAiInvoiceExtractor(IConfiguration config)
        {
            _apiKey = config["OpenAI:ApiKey"];
            _model = config["OpenAI:Model"];

            _http = new HttpClient();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<DynamicInvoiceResult> ExtractAsync(string ocrText)
        {
            return await RetryAgent.ExecuteAsync(async () =>
            {
                var prompt = @$"
                                 You are an invoice data extraction engine.
                                 
                                 Rules:
                                 - Extract ALL available invoice fields dynamically
                                 - Return ONLY valid JSON
                                 - Missing fields must be null
                                 - Include a confidence score between 0 and 1
                                 - Calculate confidence based on OCR quality and field presence
                                 JSON format:
                                 {{
                                   ""FieldSelectionVm"": {{ ""invoice_number"": """", ""date"": """", ""total"": """" }},
                                   ""confidence"": """"
                                 }}
                                 
                                 Invoice Text:
                                 {ocrText}
                                 ";

                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                    new { role = "user", content = prompt }
                }
                };

                var response = await _http.PostAsync(
                    "https://api.openai.com/v1/chat/completions",
                    new StringContent(
                        JsonConvert.SerializeObject(requestBody),
                        Encoding.UTF8,
                        "application/json"
                    )
                );

                var raw = await response.Content.ReadAsStringAsync();

                // 🔥 SAFE JSON EXTRACTION
                var jsonText = ExtractJson(raw);
                var openAiResponse =
                 JsonConvert.DeserializeObject<OpenAiChatCompletionResponse>(raw);

                string content =
                    openAiResponse!.Choices[0].Message.Content;

                string cleanJson = NormalizeJson(ExtractJson(content));

                return JsonConvert.DeserializeObject<DynamicInvoiceResult>(cleanJson)!;
            });
        }

        // Removes ```json ``` and junk
        private string ExtractJson(string raw)
        {
            var start = raw.IndexOf('{');
            var end = raw.LastIndexOf('}');
            return raw.Substring(start, end - start + 1);
        }
        string NormalizeJson(string input)
        {
            input = input.Trim();

            // Case 1: Already JSON object
            if (input.StartsWith("{") || input.StartsWith("["))
                return input;

            // Case 2: JSON inside string
            return JsonConvert.DeserializeObject<string>(input)!;
        }
    }

}
