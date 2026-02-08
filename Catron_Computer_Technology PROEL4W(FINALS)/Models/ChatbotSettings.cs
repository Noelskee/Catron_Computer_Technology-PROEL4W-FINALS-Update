namespace Catron_Computer_Technology_PROEL4W_FINALS_.Models
{
    public class ChatbotSettings
    {
        public string ApiKey { get; set; }
        public string ApiUrl { get; set; }
        public string Model { get; set; }
        public int MaxTokens { get; set; }
        public double Temperature { get; set; }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; }
    }

    public class ChatMessageResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }

    // OpenAI API Models
    public class OpenAIRequest
    {
        public string model { get; set; }
        public List<OpenAIMessage> messages { get; set; }
        public int max_tokens { get; set; }
        public double temperature { get; set; }
    }

    public class OpenAIMessage
    {
        public string role { get; set; }
        public string content { get; set; }
    }

    public class OpenAIResponse
    {
        public List<OpenAIChoice> choices { get; set; }
    }

    public class OpenAIChoice
    {
        public OpenAIMessage message { get; set; }
    }
}
