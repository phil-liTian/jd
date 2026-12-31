using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝免密支付撤销查询请求参数（V2版本）
    /// </summary>
    public class AliNoSecV2CancelQueryRequest : AliNoSecV2PayData<AliNoSecV2QueryContent>
    {
        public AliNoSecV2CancelQueryRequest()
        {
            Method = "alipay.eco.mycar.parking.pay.query";
        }

        /// <summary>
        /// 加载参数
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var refundOrder = order as RefundOrder;
            if (refundOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            BizContent = new AliNoSecV2QueryContent
            {
                OutOrderNo = refundOrder.PayOrderId,
                PlateColor = "",
                PlateNo = ""
            };
            SignType = "RSA2";
        }
    }
}
