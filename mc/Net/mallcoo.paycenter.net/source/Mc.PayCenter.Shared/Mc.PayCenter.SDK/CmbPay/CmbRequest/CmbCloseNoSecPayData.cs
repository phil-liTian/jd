using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbCloseNoSecPayData: ICmbRequestData
    {
        /// <summary>
        /// 请求时间,商户发起该请求的当前时间，精确到秒。 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 交易码，固定为CMDB
        /// </summary>
        [HttpParam("txCode")]
        public string txCode { get; set; }
        /// <summary>
        /// 商户分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }
        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }
        /// <summary>
        /// 该请求的商户交易流水号，全局唯一
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }
        /// <summary>
        /// 客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }
        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            txCode = "CMGB";
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            merchantSerialNo = now.Ticks.ToString();  //System.Guid.NewGuid().ToString("N")
            agrNo = "";
        }
    }
}
