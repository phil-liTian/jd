using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 更新支付公钥
    /// </summary>
    public class PubKeyParams : ICmbRequestData
    {
        /// <summary>
        /// 商户发起该请求的当前时间，精确到秒 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "dateTime")]
        public string DateTime { get; set; }

        /// <summary>
        /// 交易码,固定为“FBPK”
        /// </summary>
        [HttpParam("txCode")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "txCode")]
        public string TxCode { get; set; }

        /// <summary>
        /// 商户分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "branchNo")]
        public string BranchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "merchantNo")]
        public string MerchantNo { get; set; }


        void ICmbRequestData.AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            PaymentOrder order = _order as PaymentOrder;
            var now = System.DateTime.Now;
            DateTime = now.ToString("yyyyMMddHHmmss");
            TxCode = "FBPK";
            BranchNo = account.BranchNo;
            MerchantNo = account.MerchantNo;
        }
    }
}
