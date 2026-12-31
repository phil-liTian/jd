using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    public class JdPayRenfundQueryRequest : JdPayBase
    {
        [HttpParam("tradeType")]
        public string tradeType { get; set; }
        [HttpParam("merchant")]
        public string merchant { get; set; }
        [HttpParam("tradeNum")]
        public string tradeNum { get; set; }
        [HttpParam("oTradeNum")]
        public string oTradeNum { get; set; }

        public JdPayRenfundQueryRequest()
        {
            tradeType = "1";
        }

        public override void InitOrder(object order, JdPayAccount account)
        {
            var refundOrder = order as RefundOrder;
            if (refundOrder == null)
                throw new Exception("订单数据异常");
            merchant = account.MchId;
            tradeNum = refundOrder.Id;
            oTradeNum = refundOrder.PayOrderId;
        }
    }
}
