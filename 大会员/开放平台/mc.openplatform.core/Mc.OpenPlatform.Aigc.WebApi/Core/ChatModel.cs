namespace Mc.OpenPlatform.Aigc.WebApi.Core
{
    public class ChatModel
    {
        public string Id { get; set; }
        public bool Finish { get; set; }
        public List<Choice> Choices { get; set; }
        public string Msg { get; set; }
        public Usage Usage { get; set; }
        public long OrderID { get; set; } // 这个属性在原始 JSON 中不存在，但您的代码中使用了它
    }
    public class Choice
    {
        public int Index { get; set; }
        public string FinishReason { get; set; }
        public Message Message { get; set; }
    }

    public class Message
    {
        public string Content { get; set; }
        public string Role { get; set; }
        public object ToolCalls { get; set; }
    }

    public class Usage
    {
        public int CompletionToken { get; set; }
        public int PromptToken { get; set; }
    }
}
