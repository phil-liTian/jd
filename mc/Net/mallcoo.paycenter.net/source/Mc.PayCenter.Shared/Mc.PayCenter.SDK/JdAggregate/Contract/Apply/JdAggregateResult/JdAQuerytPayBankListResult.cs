using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 查询支付银行返回结果
    /// </summary>
    public class JdAQuerytBankListResult
    {
        /// <summary>
        ///附件信息集合
        /// </summary>
        [JsonProperty("payBankList")]
        public List<JdAQuerytBankListModel> PayBankList { get; set; }
    }
    /// <summary>
    /// 查询支付银行实体
    /// </summary>
    public class JdAQuerytBankListModel
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        [JsonProperty("num")]
        public string Num { get; set; }
        /// <summary>
        /// 产品二级商户编号
        /// </summary>
        [JsonProperty("rate")]
        public string Rate { get; set; }
    }
}
