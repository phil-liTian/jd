using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 查询结算信息结果集
    /// </summary>
    public class JdAQuerySettleInfoResult
    {
        /// <summary>
        /// 结算编号
        /// </summary>
        [JsonProperty("settleNum")]
        public string SettleNum { get; set; }
        /// <summary>
        /// 银行账户名称
        /// </summary>
        [JsonProperty("bankAccountName")]
        public string BankAccountName { get; set; }
        /// <summary>
        /// 银行账户卡号
        /// </summary>
        [JsonProperty("bankAccountNum")]
        public string BankAccountNum { get; set; }
        /// <summary>
        /// 商户所属省份
        /// </summary>
        [JsonProperty("province")]
        public string Province { get; set; }
        /// <summary>
        /// 商户所属城市
        /// </summary>
        [JsonProperty("city")]
        public string City { get; set; }
        /// <summary>
        /// 银行名称
        /// </summary>
        [JsonProperty("bankName")]
        public string BankName { get; set; }
        /// <summary>
        /// 银行支行名称
        /// </summary>
        [JsonProperty("bankBranchName")]
        public string BankBranchName { get; set; }
        /// <summary>
        /// 起结金额
        /// </summary>
        [JsonProperty("settleAmount")]
        public string SettleAmount { get; set; }
        /// <summary>
        /// 结算状态
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        [JsonProperty("payBankList")]
        public string PayBankList { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        [JsonProperty("accountType")]
        public string AccountType { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        [JsonProperty("privateType")]
        public string PrivateType { get; set; }
        /// <summary>
        /// 银行预留手机号
        /// </summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }
        /// <summary>
        /// 结算人身份证号
        /// </summary>
        [JsonProperty("settlerCertificateCode")]
        public string SettlerCertificateCode { get; set; }
        /// <summary>
        /// 结算人身份证开始时间
        /// </summary>
        [JsonProperty("settlerCertificateStartDate")]
        public string SettlerCertificateStartDate { get; set; }
        /// <summary>
        /// 结算人身份证结束时间
        /// </summary>
        [JsonProperty("settlerCertificateEndDate")]
        public string SettlerCertificateEndDate { get; set; }
       
    }
}
