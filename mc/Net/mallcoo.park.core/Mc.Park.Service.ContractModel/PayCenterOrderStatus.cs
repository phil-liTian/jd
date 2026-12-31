using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public enum PayState
    {
        None = 0,
        Watting = 1,
        Paying = 2,
        Success = 3,
        Closed = 4,
        NoSecAccept = 5,
        NoSecFail = 6
    }

    public enum PayChannel
    {
        None = 0,
        AliAppPayV1 = 2,
        WxMpPay = 8,
        WxOpenPay = 9,
        AliWapPayV1 = 10,
        UnionPay = 13,
        PaPay = 18,
        UmsWxPay = 19,
        AliNoSec = 20,
        AliJsPay = 21,
        WftWx = 22,
        WxNoSec = 23,
        AliAppPay = 88,
        AliWapPay = 89,
        PaOffLine = 99999
    }

    public class PayCenterOrderStatus
    {
        public string PayOrderId { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayOrderState { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayOrderAmount { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayChannel Channel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付完成时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 通知车场
        /// </summary>
        public Enum.ExternCallStatus ExternCallStatus { get; set; }

        public Enum.ParkOrderStatus ParkOrderStatus { get; set; }
    }

    public class GetPayCenterRequest : RequestModel,ISearchKey
    {
        public string OrderTradeNo { get; set; }

        public int Count { get; set; }

        public string GetSearchKey()
        {
            return OrderTradeNo;
        }
    }

    public class GetPayCenterResponse : ResponseModel<PayCenterOrderStatus>
    {

    }
}
