using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
{
    public class GetChatRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallId { get; set; }
        /// <summary>
        ///场景值
        /// </summary>
        public string scenarioIdNo { get; set; }


        public string sessionID { get; set; }

        public long userId { get; set; }

        public List<ContentInfo> inputList { get; set; } 

        public List<ContentInfo> userPromptList { get; set; }

        public GetChatRequest() {
            inputList = new List<ContentInfo>();
            userPromptList= new List<ContentInfo>();
        }

    }

    public class ContentInfo
    {
        public string content { get; set; }

        public int index { get; set; }
    }
}