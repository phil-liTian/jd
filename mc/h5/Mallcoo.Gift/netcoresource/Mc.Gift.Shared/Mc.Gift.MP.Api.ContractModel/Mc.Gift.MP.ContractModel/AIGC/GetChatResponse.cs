using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.AIGC
{
    public class GetChatResponse
    {
        public int m { get; set; }

        public BizResult d { get; set; }
    }

    public class BizResult
    {
        public int bizCode { get; set; }


        public ChatModel data { get; set; }


        public string msg { get; set; }
    }

    public class ChatModel
    {
        public string msg { get; set; }

        public bool finish { get; set; }

        public string id { get; set; }

        public List<ChoiceInfoModel> choices { get; set; }
    }

    public class ChoiceInfoModel
    {
        public int index { get; set; }
        public string finishReason { get; set; }

        public MessageInfo message { get; set; }
    }

    public class MessageInfo { 
        public string content { get; set; }
        public string role { get; set; }

        public string toolCalls { get; set; }
    }
}
