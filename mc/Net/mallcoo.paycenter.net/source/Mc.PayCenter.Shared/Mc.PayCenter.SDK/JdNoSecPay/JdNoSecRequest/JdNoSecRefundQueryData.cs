using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecRefundOrderQueryData : IJdRequestData
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 二级商户号
        /// </summary>
        [HttpParam("merchantNo")]
        [JsonProperty("merchantNo")]
        public string MerchantNo { get; set; }

        //public JdNoSecRefundOrderQueryData(RefundOrder order, JdNoSecPayAccount account)
        //{
        //    OutTradeNo = order.Id;
        //    MerchantNo = account.MchId;
        //}

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="account"></param>
        /// <param name="_order"></param>
        public void AssembleData<TOrder>(JdNoSecPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            OutTradeNo = order.Id;
            MerchantNo = account.MchId;
        }
    }
}
