using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
{
    public class GetChatResponse
    {
        public int code { get; set; }

        public BizResult data { get; set; }
    }

    public class BizResult
    {
        public int bizCode { get; set; }


        public ChatModel data { get; set; }


        public string msg { get; set; }
    }

    public class ChatModel {
        public string msg { get; set; }

        public bool finish { get; set; }

        public string id { get; set; }

        public List<ChoiceInfoModel> choices { get; set; }
    }

    public class ChoiceInfoModel {
        public int index { get; set; }
        public string finishReason { get; set; }

        public string text { get; set; }
    }


}