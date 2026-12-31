using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{

    public class JddOpenBaseRequest
    {
        #region 以下为header中参数，参与传输数据的时候一些签名和鉴权

        /// <summary>
        /// 请求时间，格式： yyyyMMddHHmmssSSS
        /// </summary>
        [HttpParam("jrgw-request-time")]
        [JsonIgnore]
        public string header_jrgw_request_time { get; set; }

        /// <summary>
        /// 应用 ID, 即 AppID
        /// </summary>
        [HttpParam("jrgw-enterprise-user-id")]
        [JsonIgnore]
        public string header_jrgw_enterprise_user_id { get; set; }

        /// <summary>
        /// 目前外部直接“0”
        /// </summary>
        [HttpParam("jrgw-user-id-type")]
        [JsonIgnore]
        public string header_jrgw_userid_type { get; set; }

        /// <summary>
        /// 加密方式 加密方式 ：NONE、3DES_RSA
        /// </summary>
        [HttpParam("gw-encrypt-type", needSign: false)]
        [JsonIgnore]
        public string header_gw_encrypt_type { get; set; }

        /// <summary>
        /// 签名方 式：SHA256withRSA
        /// </summary>
        [HttpParam("gw-sign-type", needSign: false)]
        [JsonIgnore]
        public string header_gw_sign_type { get; set; }

        /// <summary>
        /// 签名组装方式
        /// </summary>
        [HttpParam("gw_sign", needSign: false)]
        [JsonIgnore]
        public string header_gw_sign { get; set; }

        ///// <summary>
        ///// 采用 ENV_RSA方式加密时，用于传递后的随机对称密钥，采用其他的加密方式时为null
        ///// </summary>
        //[HttpParam("jrgw-env-key", needSign: false)]
        //[JsonIgnore]
        //public string header_jrgw_env_key { get; set; }

        #endregion
    }

    /// <summary>
    /// 京东开放平台相关接口参数
    /// </summary>
    public class JddOpenBaseRequest<T> : JddOpenBaseRequest
    {
        /// <summary>
        /// 请求业务参数
        /// </summary>
        public T biz_content { get; set; }

        /// <summary>
        /// 加密
        /// </summary>
        [HttpParam("encrypt")]
        public string encrypt { get; set; }
    }
}
