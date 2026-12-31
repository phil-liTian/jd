using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay.Response
{
    /// <summary>
    /// 支付平台证书响应参数
    /// </summary>
    public class GetPayPlatformCertListResponse: WxBusinessResponseBase
    {
        /// <summary>
        /// 证书信息列表	
        /// </summary>
        [HttpParam("data")]
        public List<CertificateInfo> Data { get; set; }
    }


    /// <summary>
    /// 证书信息
    /// </summary>
    public class CertificateInfo
    {
        /// <summary>
        /// 证书序列号	
        /// </summary>
        [HttpParam("serial_no")]
        public string Serial_no { get; set; }
        /// <summary>
        /// 证书启用时间
        /// </summary>
        [HttpParam("effective_time ")]
        public DateTime Effective_Time { get; set; }
        /// <summary>
        /// 证书过期时间	
        /// </summary>
        [HttpParam("expire_time ")]
        public DateTime Expire_Time { get; set; }
        /// <summary>
        /// 业务申请编号
        /// </summary>
        [HttpParam("encrypt_certificate ")]
        public CertificateEncryptData Encrypt_Certificate { get; set; }
    }


    /// <summary>
    /// 证书加密数据
    /// </summary>
    public class CertificateEncryptData
    {
        /// <summary>
        /// 加密算法类型,目前只支持AEAD_AES_256_GCM
        /// </summary>
        [HttpParam("algorithm")]
        public string Algorithm { get; set; }
        /// <summary>
        /// 数据密文，Base64编码后的支付结果数据密文
        /// </summary>
        [HttpParam("ciphertext")]
        public string Ciphertext { get; set; }
        /// <summary>
        /// 附加数据
        /// </summary>
        [HttpParam("associated_data")]
        public string Associated_Data { get; set; }
        /// <summary>
        /// 随机串，加密使用的随机串
        /// </summary>
        [HttpParam("nonce")]
        public string Nonce { get; set; }
    }
}
