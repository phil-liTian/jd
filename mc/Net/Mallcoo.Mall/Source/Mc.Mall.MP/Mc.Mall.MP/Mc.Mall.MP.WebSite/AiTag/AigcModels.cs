using System.Collections.Generic;

namespace Mc.Mall.MP.WebSite.AiTag
{
    // 对接 mc-assistant-proxy 的请求及响应协议。
    // 属性名与 AIGC JSON 协议保持一致。
    public class RequestSpec
    {
        public long mallID { get; set; }
        public long userId { get; set; }
        public int invokeType { get; set; }
        public string sessionID { get; set; }
        public string scenarioIdNo { get; set; }
        public List<PromptSpec> inputList { get; set; }
        public List<PromptSpec> userPromptList { get; set; }
        public string toolChoice { get; set; }
        public List<ToolNameModel> toolNameList { get; set; }
        public List<object> toolHistoryList { get; set; } = new List<object>();
    }

    public class PromptSpec
    {
        public int index { get; set; }
        public string role { get; set; }
        public string content { get; set; }

        public PromptSpec(string content)
        {
            this.content = content;
            role = "user";
        }
    }

    public class ToolNameModel
    {
        public string type { get; set; } = "function";
        public string name { get; set; }

        public ToolNameModel(string name)
        {
            this.name = name;
        }
    }

    public class ResultVO<T>
    {
        public int m { get; set; }
        public string e { get; set; }
        public T d { get; set; }
    }

    public class BizResult<T>
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public T data { get; set; }
    }

    public class ResponseChoices
    {
        public List<Choice> choices { get; set; }
    }

    public class Choice
    {
        public ChoiceMessageModel message { get; set; }
    }

    public class ChoiceMessageModel
    {
        public string content { get; set; }
        public List<ToolCallDto> toolCalls { get; set; }
    }

    public class ToolCallDto
    {
        public string id { get; set; }
        public string type { get; set; }
        public FunctionCall function { get; set; }
    }

    public class FunctionCall
    {
        public string name { get; set; }
        public string arguments { get; set; }
    }

    public class MerchantTagsArgument
    {
        public List<MerchantTagsMerchant> merchants { get; set; }
    }

    public class MerchantTagsMerchant
    {
        public string merchant_id { get; set; }
        public List<string> tags { get; set; }
    }
}
