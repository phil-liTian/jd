using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class MessageResult<TData>
    {
        public string topicName { get; set; }
        public string ackIndex { get; set; }
        public List<Message<TData>> messages { get; set; }
    }

    public class Message<TData>
    {
        public string messageId { get; set; }

        public string messageBody { get; set; }

        [JsonIgnore]
        public TData MessageBody { get; set; }

        /// <summary>
        /// 对应到接口返回的MAP结构
        /// </summary>
        public Dictionary<string, string> properties { get; set; }
    }
}
