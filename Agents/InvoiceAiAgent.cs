using InvoiceAgenticAI.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace InvoiceAgenticAI.Agents
{
    public class InvoiceAiAgent
    {
        private readonly HttpClient _http;

        public InvoiceAiAgent(IConfiguration config)
        {
            _http = new HttpClient();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", config["OpenAI:ApiKey"]);
        }

        public async Task<InvoiceDynamic> ExtractAsync(string text, List<string> fields)
        {
            var prompt = $"""
                              Extract ONLY these fields: {string.Join(",", fields)}
                              Return JSON only. Missing fields = null.
                              Invoice text:
                              {text}
                              """;

            var body = new
            {
                model = "gpt-4o-mini",
                messages = new[] {
                new { role="system", content="Invoice extraction agent" },
                new { role="user", content=prompt }
            }
            };

            var res = await _http.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(JsonConvert.SerializeObject(body),
                Encoding.UTF8, "application/json"));

            dynamic json = JsonConvert.DeserializeObject(await res.Content.ReadAsStringAsync());
            return JsonConvert.DeserializeObject<InvoiceDynamic>(
                (string)json.choices[0].message.content);
        }
    }
}
