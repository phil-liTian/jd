using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.MP
{
    public class BIAPIResponse<TData> : ResponseModel<IEnumerable<TData>> where TData : BIAPIResponseModel
    {

    }

    public class BIAPIResponseModel
    {
        public string Date { get; set; }
        public string MallName { get; set; }
        public long MallID { get; set; }
        //public string ParkName { get; set; }
        public string ShowDate { get; set; }
    }

    /// <summary>
    /// 营收统计
    /// </summary>
    public class RevenueStatisticsResponse : BIAPIResponse<RevenueStatisticsModel>
    {

    }

    /// <summary>
    /// 营收统计
    /// </summary>
    public class RevenueStatisticsModel : BIAPIResponseModel
    {
        /// <summary>
        /// 临停收入
        /// </summary>
        public double TemporaryParkingAmount { get; set; }
        /// <summary>
        /// 固定收入
        /// </summary>
        public double StableAmount { get; set; }
    }

    public class IndicatorStatisticsResponse : BIAPIResponse<IndicatorStatisticsModel>
    {

    }
    public class IndicatorStatisticsModel : BIAPIResponseModel
    {
        public string ParkName { get; set; }
        /// <summary>
        /// 临停收入
        /// </summary>
        public double TemporaryParkingAmount { get; set; }
        /// <summary>
        /// 固定收入
        /// </summary>
        public double StableAmount { get; set; }
        /// <summary>
        /// 收入指标
        /// </summary>
        public double TargetAmount { get; set; }
        /// <summary>
        /// 指标完成率
        /// </summary>
        public double Rate { get; set; } = -1;
    }


    public class RevenueStructureResponse : BIAPIResponse<RevenueStructureModel>
    {

    }

    public class RevenueStructureModel : BIAPIResponseModel
    {
        public double PaymentAmount { get; set; }

        public double TotalFreeAmount { get; set; }
        public double ExceptionAmount { get; set; }
    }

    public class RevenueOnlineAndOfflineResponse : BIAPIResponse<RevenueOnlineAndOfflineModel>
    {
    }

    public class RevenueOnlineAndOfflineModel : BIAPIResponseModel
    {
        public double OnlinePaymentAmount { get; set; }
        public double OnlineRate { get; set; } = 100;

        public double OfflinePaymentAmount { get; set; }
        public double OfflineRate { get; set; }
    }
    public class RevenueTemporaryParkingDetailResponse : BIAPIResponse<RevenueTemporaryParkingDetialModel>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class RevenueTemporaryParkingDetialModel : BIAPIResponseModel
    {
        public string ParkName { get; set; }
        public string OrderID { get; set; }
        public string PlateNo { get; set; }
        public string EntryTime { get; set; }
        public string LeaveTime { get; set; }
        public string PaymentTime { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string PaymentType { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string PaymentMethod { get; set; }
        /// <summary>
        /// 停留时长(分钟)
        /// </summary>
        public double Duration { get; set; }
        public double CouponAmount { get; set; }
        public double BonusAmount { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public double PaymentAmount { get; set; }
        /// <summary>
        /// 订单总价
        /// </summary>
        public double OrderTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double OrderDurationPrice { get; set; }
        /// <summary>
        /// 异常金额
        /// </summary>
        public double ExceptionAmount { get; set; }

        #region 优惠信息
        public double MallDuration { get; set; }
        public double MallAmount { get; set; }
        public double MallCardDuration { get; set; }
        public double MallCardAmount { get; set; }
        public double MallXCDuration { get; set; }
        public double MallXCAmount { get; set; }
        public double MallCardXCDuration { get; set; }
        public double MallCardXCAmount { get; set; }

        public double BonusDuration { get; set; }
        public double BonusXCDuration { get; set; }
        public double BonusXCAmount { get; set; }
        public double SuperimposedCouponDuration { get; set; }
        public double TotalCouponDuration { get; set; }
        public double TotalCouponAmount { get; set; }
        public double SuperimposedCouponAmount { get; set; }
        public double NotSuperimposedCouponDuration { get; set; }
        public double NotSuperimposedCouponAmount { get; set; }
        #endregion
    }

    public class RevenueStableParkingDetailResponse : BIAPIResponse<RevenueStableParkingDetialModel>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class RevenueStableParkingDetialModel : BIAPIResponseModel
    {
        public string ParkName { get; set; }
        public string OrderID { get; set; }
        public string PlateNo { get; set; }
        public string EntryTime { get; set; }
        public string LeaveTime { get; set; }
        public string PaymentTime { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double PaymentAmount { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public double OrderAmount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string PaymentType { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string PaymentMethod { get; set; }
        /// <summary>
        /// 停留时长(分钟)
        /// </summary>
        public double Duration { get; set; }
        /// <summary>
        /// 月租生效日期
        /// </summary>
        public string ApplyTime { get; set; }
        /// <summary>
        /// 月租过期日期
        /// </summary>
        public string ExpireTime { get; set; }
    }

    public class ReportTemporaryResponse : BIAPIResponse<ReportTemporaryModel>
    {

    }
    public class ReportTemporaryModel : BIAPIResponseModel
    {
        public string ParkName { get; set; }
        /// <summary>
        /// 订单总额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public double PaymentAmount { get; set; }
        /// <summary>
        /// 券抵扣
        /// </summary>
        public double CouponAmountTotal { get; set; }
        /// <summary>
        /// 积分抵扣
        /// </summary>
        public double BonusAmountTotal { get; set; }
        /// <summary>
        /// 会员权益抵扣
        /// </summary>
        public double MemberAmountTotal { get; set; }
        /// <summary>
        /// 商场补贴
        /// </summary>
        public double MallAmountTotal { get; set; }
        /// <summary>
        /// 总计优惠总和
        /// </summary>
        public double TotalFreeAmount { get; set; }
        /// <summary>
        /// 支付宝金额
        /// </summary>
        public double AlipayAmount { get; set; }
        /// <summary>
        /// 微信金额
        /// </summary>
        public double WeChatAmount { get; set; }
        /// <summary>
        /// 银联金额
        /// </summary>
        public double UnionPayAmount { get; set; }
        /// <summary>
        /// 线下金额
        /// </summary>
        public double OnlineAmount { get; set; }
        /// <summary>
        /// 支付宝笔数
        /// </summary>
        public long AlipayTotal { get; set; }
        /// <summary>
        /// 微信笔数
        /// </summary>
        public long WeChatTotal { get; set; }
        /// <summary>
        /// 权益笔数
        /// </summary>
        public long PrivilegeTotal { get; set; }
        /// <summary>
        /// 其他笔数
        /// </summary>
        public long OtherTotal { get; set; }
        /// <summary>
        /// 总笔数
        /// </summary>
        public long Total { get; set; }
        /// <summary>
        /// 使用积分数
        /// </summary>
        public double BonusTotal { get; set; }
        /// <summary>
        /// 使用积分笔数
        /// </summary>
        public long BonusOrderTotal { get; set; }
        /// <summary>
        /// 线上占比
        /// </summary>
        public double OnlineRate
        {
            get
            {
                if (OfflineAmount > 0)
                {
                    return Math.Round((OnlineAmount * 100 / (OnlineAmount + OfflineAmount)), 2);
                }
                else
                {
                    return 100;
                }
            }
        }
        /// <summary>
        /// 线上金额
        /// </summary>
        public double OfflineAmount { get; set; }
        /// <summary>
        /// 线下占比
        /// </summary>
        public double OffLineRate
        {
            get
            {
                //if (OnlineAmount > 0)
                //{
                //    return Math.Round((OfflineAmount / (OnlineAmount + OfflineAmount)), 4) * 100;
                //}
                //else
                //{
                //    return 100;
                //}
                return Math.Round(100 - OnlineRate, 2);
            }
        }
        /// <summary>
        /// 开票占比
        /// </summary>
        public double InvoiceRate { get; set; }
        /// <summary>
        /// 异常金额
        /// </summary>
        public double ExceptionAmount { get; set; }
        /// <summary>
        /// 其他金额
        /// </summary>
        public double OtherAmount { get; set; }
        /// <summary>
        /// 现金
        /// </summary>
        public double CashAmount { get; set; }

        #region 优惠信息
        public double MallDuration { get; set; }
        public double MallAmount { get; set; }
        public double MallCardDuration { get; set; }
        public double MallCardAmount { get; set; }
        public double MallXCDuration { get; set; }
        public double MallXCAmount { get; set; }
        public double MallCardXCDuration { get; set; }
        public double MallCardXCAmount { get; set; }
        public double BonusDuration { get; set; }
        public double BonusXCDuration { get; set; }
        public double BonusXCAmount { get; set; }
        public double SuperimposedCouponDuration { get; set; }
        public double SuperimposedCouponAmount { get; set; }
        public double NotSuperimposedCouponDuration { get; set; }
        public double NotSuperimposedCouponAmount { get; set; }
        /// <summary>
        /// 停车券抵扣时长
        /// </summary>
        public double TotalCouponDuration { get; set; }

        /// <summary>
        /// 停车券抵扣金额
        /// </summary>
        public double TotalCouponAmount { get; set; }
        #endregion
    }

    public class ReportStableResponse : BIAPIResponse<ReportStableModel>
    {

    }
    public class ReportStableModel : BIAPIResponseModel
    {
        public string ParkName { get; set; }
        /// <summary>
        /// 订单总额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public double PaymentAmount { get; set; }
        /// <summary>
        /// 支付宝
        /// </summary>
        public double AlipayAmount { get; set; }
        /// <summary>
        /// 微信
        /// </summary>
        public double WeChatAmount { get; set; }
        /// <summary>
        /// 银联
        /// </summary>
        public double UnionPayAmount { get; set; }
        /// <summary>
        /// 现金
        /// </summary>
        public double CashAmount { get; set; }
        /// <summary>
        /// 其他
        /// </summary>
        public double OtherPayAmount { get; set; }
    }

    public class ParkingTimeResponse : BIAPIResponse<ParkingTimeModel>
    { }
    public class ParkingTimeModel : BIAPIResponseModel
    {
        public double Total { get; set; }
        public double LessFifteen { get; set; }
        public double FifteenToThirty { get; set; }
        public double ThirtyToOneHour { get; set; }
        public double TwoHours { get; set; }
        public double ThreeHours { get; set; }
        public double FourHours { get; set; }
        public double FiveHours { get; set; }
        public double SixHours { get; set; }
        public double SevenHours { get; set; }
        public double EightHours { get; set; }
        public double MoreThan { get; set; }
    }

    public class EntryLeaveResponse : BIAPIResponse<EntryLeaveModel> { }
    public class EntryLeaveModel : BIAPIResponseModel
    {
        /// <summary>
        /// 进场车流数
        /// </summary>
        public long Entry { get; set; }
        /// <summary>
        /// 离场车流数
        /// </summary>
        public long Leave { get; set; }
        /// <summary>
        /// 昨日进场车流数
        /// </summary>
        public long EntryYesterDay { get; set; }
        /// <summary>
        /// 车位周转率 = 进场车流数 / 总停车泊位数 * 100%
        /// </summary>
        public decimal Rate { get; set; } = 0;
        /// <summary>
        /// 昨日订单总数(废弃)
        /// </summary>
        public long OrderCount { get; set; }
        /// <summary>
        /// 昨日的订单时间(废弃)
        /// </summary>
        public string OrderDate { get; set; }
        /// <summary>
        /// 总停车泊位数
        /// </summary>
        public long TotalCount { get; set; }
    }

    public class YesterdayOrderResponse : BIAPIResponse<YesterdayOrderModel> { }

    public class YesterdayOrderModel : BIAPIResponseModel
    {

    }

}
