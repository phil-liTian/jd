using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合增开签约相关请求返回参数(合利宝码付，合利宝Pos)
    /// </summary>
    public class JdaApplyAddtionalProductSignResult
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 签约状态
        /// </summary>
        [JsonProperty("signStatus")]
        public string SignStatus { get; set; }

        /// <summary>
        /// 渠道商编
        /// </summary>
        [JsonProperty("merchantNo")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 请求接口
        /// </summary>
        [JsonProperty("interfaceName")]
        public string InterfaceName { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        [JsonProperty("email")]
        public string Email { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 法人身份证号
        /// </summary>
        [JsonProperty("legalPersonID")]
        public string LegalPersonID { get; set; }

        /// <summary>
        /// 法人姓名
        /// </summary>
        [JsonProperty("legalPerson")]
        public string LegalPerson { get; set; }

        /// <summary>
        /// 商户签约名 
        /// </summary>
        [JsonProperty("signName")]
        public string SignName { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        [JsonProperty("address")]
        public string Address { get; set; }
        /// <summary>
        /// 回调地址
        /// </summary>
        [JsonProperty("callBackUrl")]
        public string CallBackUrl { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        [JsonProperty("actionUrl")]
        public string ActionUrl { get; set; }

        /// <summary>
        /// 签名数据
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }

        /// <summary>
        /// 数据体
        /// </summary>
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// 请求流水号
        /// </summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }

    }
}
