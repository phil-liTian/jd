using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 消息推送的消息体Model
    /// </summary>
    public class ReceiveMsgModel
    {
        /// <summary>
        /// 消息种类
        /// </summary>
        public int tag { get; set; }

        /// <summary>
        /// 消息唯一标示id。消息存在重推或重复发送的可能，请开发者做好幂等处理。
        /// 当前字符串长度是68位，该字段长度存在增加的可能性，建议做好长度兼容，以防止处理异常，建议预留长度100个字符串。
        /// </summary>
        public string msg_id { get; set; }

        /// <summary>
        /// 消息体具体数据（每个类型的消息体结构都不一样）
        /// </summary>
        public string data { get; set; }
    }
}
