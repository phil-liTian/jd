using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon.Model
{
    public class WxNotify
    {
        /// <summary>
        /// 通知的唯一ID
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 通知创建的时间，格式为yyyyMMddHHmmss
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 通知的类型，支付成功通知的类型为TRANSACTION.SUCCESS
        /// </summary>
        public string event_type { get; set; }
        /// <summary>
        /// 通知的资源数据类型，支付成功通知为encrypt-resource
        /// </summary>
        public string resource_type { get; set; }
        /// <summary>
        /// 回调摘要
        /// </summary>
        public string summary { get; set; }
        /// <summary>
        /// 通知数据
        /// </summary>
        public WxNotifyResource resource { get; set; }
        public WxNotify()
        {
            resource = new WxNotifyResource();
        }
    }

    public class WxNotifyResource
    {
        /// <summary>
        /// 对支付结果数据进行加密的加密算法，目前只支持AEAD_AES_256_GCM
        /// </summary>
        public string algorithm { get; set; }
        /// <summary>
        /// Base64编码后的支付结果数据密文
        /// </summary>
        public string ciphertext { get; set; }
        /// <summary>
        /// 附加数据
        /// </summary>
        public string associated_data { get; set; }
        /// <summary>
        /// 加密使用的随机串
        /// </summary>
        public string nonce { get; set; }
        /// <summary>
        /// 原始回调类型
        /// </summary>
        public string original_type { get; set; }
        /// <summary>
        /// 解密结果
        /// </summary>
        public string decodeResult { get; set; }
        public WxNotifyResource()
        {
            decodeResult = string.Empty;
        }
    }
}