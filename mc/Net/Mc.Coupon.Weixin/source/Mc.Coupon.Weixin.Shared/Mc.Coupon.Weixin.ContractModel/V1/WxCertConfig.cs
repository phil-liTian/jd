using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.Coupon.Weixin.ContractModel.V1
{
    /// <summary>
    /// 微信券签名参数
    /// </summary>
    public class WxCertConfig
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ServerMchId { get; set; }
        /// <summary>
        /// 商户证书（已解析）
        /// </summary>
        public X509Certificate2 X509 { get; set; }
    }
}