using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.LeaseOA
{
    /// <summary>
    /// 
    /// </summary>
    public class LeaseOrderModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 物品ID
        /// </summary>
        public long LID { get; set; }

        /// <summary>
        /// 物品名称
        /// </summary>
        public string LName { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 租借数量
        /// </summary>
        public int Num { get; set; }
        /// <summary>
        /// 押金金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 预约时间
        /// </summary>
        public DateTime? ReservationTime { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? PayTime { get; set; }
        /// <summary>
        /// 租借时间
        /// </summary>
        public DateTime? LeaseTime { get; set; }
        /// <summary>
        /// 归还时间
        /// </summary>
        public DateTime? RemandTime { get; set; }
        /// <summary>
        /// 限制归还时间
        /// </summary>
        public DateTime? RemandLimitTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }
        /// <summary>
        /// 退款ID
        /// </summary>
        public string refundOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        //public List<LeaseOrderRecordLog> Logs { get; set; }
        /// <summary>
        /// 租借期限
        /// </summary>
        public TimeSpan LeaseTimeLimit { get; set; }
        /// <summary>
        /// 期限临近时间-分
        /// </summary>
        public int LeaseTimeLimitNear { get; set; }
        #region 2021-01-13 增加物品租借期限
        /// <summary>
        /// 物品租借期限
        /// </summary>
        public int DateLimitType { get; set; }
        public string LossRemark { get; set; }
        #endregion

        #region 2.0 改版
        public bool IsOpenBonusExchange { get; set; }
        public ServiceCharge ServiceCharge { get; set; }
        /// <summary>
        /// 使用费+超时费
        /// </summary>
        public string UFOrderNo { get; set; }
        public double UFAmount { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int UFPayType { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string UFPayOrderID { get; set; }
        /// <summary>
        /// 退款ID
        /// </summary>
        public string UFRefundOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string UFPaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int UFStatus { get; set; }
        public DateTime UFPayTime { get; set; }
        /// <summary>
        /// 领取点
        /// </summary>

        public StockAddressModel ReceivekAddress { get; set; }
        /// <summary>
        /// 归还地点
        /// </summary>
        public StockAddressModel RemandAddress { get; set; }
        public decimal OverTimeMoney { get; set; }
        #endregion

        /// <summary>
        /// 退款成功时间
        /// </summary>
        public DateTime? RefundTime { get; set; }

    }

}
