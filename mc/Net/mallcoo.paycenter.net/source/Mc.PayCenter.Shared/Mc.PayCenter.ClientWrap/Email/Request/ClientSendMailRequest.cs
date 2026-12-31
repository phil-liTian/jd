using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.ClientWrap
{
	public class ClientSendMailRequest
	{
        /// <summary>
        /// 业务Id
        /// </summary>
        [JsonProperty("senderId")]
        public int SenderId { get; set; }

        /// <summary>
        ///是否html
        /// </summary>
        [JsonProperty("isHtml")]
        public bool IsHtml { get; set; }

        /// <summary>
        ///接收邮箱
        /// </summary>
        [JsonProperty("to")]
        public string To { get; set; }

        /// <summary>
        ///主题
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// 邮件内容
        /// </summary>
        [JsonProperty("content")]
        public string Content { get; set; }




    }
}
