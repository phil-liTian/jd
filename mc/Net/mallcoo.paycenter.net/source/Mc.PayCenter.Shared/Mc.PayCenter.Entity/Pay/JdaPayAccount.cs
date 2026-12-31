using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 京东聚合支付所使用的支付账号
    /// </summary>
    public class JdaPayAccount : CombinePayAccount
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        public string AgentNum { get; set; }

        /// <summary>
        /// 私钥，参与签名
        /// </summary>
        public string SecretKey { get; set; }

        /// <summary>
        /// 公钥，放置在请求头
        /// </summary>
        public string Accesskey { get; set; }

        /// <summary>
        /// 二级商户号
        /// </summary>
        public string SubMerchantCode { get; set; }

        /// <summary>
        /// 京东开放平台公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 客户端盐值
        /// </summary>
        public string Md5Salt { get; set; }

        /// <summary>
        /// 商户私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 私钥证书密钥
        /// </summary>
        public string CertPwd { get; set; }

        /// <summary>
        /// 京东白条开通的渠道号
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 二级渠道活动码，用于在channelName无法单独标记运营数据的情况
        /// </summary>
        public string SecondCode { get; set; }

    }
}
