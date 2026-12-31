using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 岭南天地 智能客服消息推送
    /// </summary>
    public class CustomerServicePushRequest:BaseRequest
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        public string Timestamp { get; set; }
        /// <summary>
        /// 随机数
        /// </summary>
        public string Nonce { get; set; }
        /// <summary>
        /// 加密类型
        /// </summary>
        public string EncryptType { get; set; }
        /// <summary>
        /// 签名，用于验证消息体的正确性
        /// </summary>
        public string MsgSignature { get; set; }
        /// <summary>
        /// xml请求体
        /// </summary>
        public string XmlContent { get; set; }
    }
}
