namespace InvoiceAgenticAI.Models
{
    public class OpenAiChatCompletionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public long Created { get; set; }
        public string Model { get; set; } = string.Empty;
        public List<Choice> Choices { get; set; } = new();
        public Usage Usage { get; set; } = new();
        public string Service_Tier { get; set; } = string.Empty;
        public string System_Fingerprint { get; set; } = string.Empty;
    }

    public class Choice
    {
        public int Index { get; set; }
        public Message Message { get; set; } = new();
        public object? Logprobs { get; set; }
        public string Finish_Reason { get; set; } = string.Empty;
    }

    public class Message
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public object? Refusal { get; set; }
        public List<object> Annotations { get; set; } = new();
    }

    public class Usage
    {
        public int Prompt_Tokens { get; set; }
        public int Completion_Tokens { get; set; }
        public int Total_Tokens { get; set; }
        public PromptTokensDetails Prompt_Tokens_Details { get; set; } = new();
        public CompletionTokensDetails Completion_Tokens_Details { get; set; } = new();
    }

    public class PromptTokensDetails
    {
        public int Cached_Tokens { get; set; }
        public int Audio_Tokens { get; set; }
    }

    public class CompletionTokensDetails
    {
        public int Reasoning_Tokens { get; set; }
        public int Audio_Tokens { get; set; }
        public int Accepted_Prediction_Tokens { get; set; }
        public int Rejected_Prediction_Tokens { get; set; }
    }

}
