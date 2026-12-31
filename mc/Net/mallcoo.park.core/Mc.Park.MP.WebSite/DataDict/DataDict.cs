using Mc.Park.Enum;
using System.Collections.Generic;

namespace Mc.Park.MP.Business
{
    public static class DataDict
    {
        #region 状态字典
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            {Status.Deleted,"删除"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Deleted,"删除"}
        };
        #endregion

        #region 车场相关
        /// <summary>
        /// 停车功能按钮类型
        /// </summary>
        public readonly static Dictionary<ParkingBuutonType, string> ParkingBuutonDict = new Dictionary<ParkingBuutonType, string>()
        {
            {ParkingBuutonType.Payed,"缴费"},
            {ParkingBuutonType.RememberParking,"记车位"},
            {ParkingBuutonType.SearchCar,"寻车"},
            {ParkingBuutonType.ParkingReserve,"预约车位"},
            {ParkingBuutonType.ParkingFeeOrder,"缴费记录"},
        };

        /// <summary>
        /// 停车订单状态
        /// </summary>
        public static readonly Dictionary<bool, string> ParkOrderDict = new Dictionary<bool, string>()
        {
            {true, "正常" },
            {false, "异常" }
        };

        /// <summary>
        /// 支付订单状态
        /// </summary>
        public static Dictionary<PayOrderStatus, string> PayOrderStatusDict = new Dictionary<PayOrderStatus, string>()
        {
            {PayOrderStatus.WaitPay, "待支付"},
            {PayOrderStatus.Payed, "已支付"},
            {PayOrderStatus.Refunding, "退款中"},
            {PayOrderStatus.RefundSuccess, "已退款"},
            {PayOrderStatus.Out, "超时"},
            {PayOrderStatus.Cencel, "撤销"},
            {PayOrderStatus.RefundFail, "退款失败"},
            {PayOrderStatus.WexinDealed, "微信已处理"}
        };

        /// <summary>
        ///  支付方式
        /// </summary>
        public static Dictionary<PayType, string> PayTypeDict = new Dictionary<PayType, string>()
        {
            {PayType.NoSelect,"未选择"},
            {PayType.AliPay, "支付宝客户端"},
            {PayType.AliPayWap, "支付宝网页端"},
            {PayType.AliAppPay,"支付宝App支付"},
            {PayType.AliWapPay,"支付宝收银台支付" },
            {PayType.WeixinPay, "微信开放平台"},
            {PayType.MpPay, "微信公众平台"},
            {PayType.Cash, "现金支付"},
            {PayType.PaPay, "平安付支付" },
            {PayType.UmsWxPay, "银联商务支付" },
            {PayType.CmbPay, "招行一网通" }
        };

        /// <summary>
        ///  支付方式
        /// </summary>
        public static Dictionary<BonusConvertTimeType, string> BonusConvertTimeDict = new Dictionary<BonusConvertTimeType, string>()
        {
            {BonusConvertTimeType.AllTime,"全部时段"},
            {BonusConvertTimeType.Holiday, "节假日"},
            {BonusConvertTimeType.PlanTime, "固定时段"},
            {BonusConvertTimeType.Weekend,"周末"},
            {BonusConvertTimeType.Workday,"工作日" }
        };

        public static Dictionary<AuthChannel, string> AuthChannelDict = new Dictionary<AuthChannel, string>()
        {
            {AuthChannel.NoChannel,"无"},
            {AuthChannel.AliPay, "支付宝"},
            {AuthChannel.WeiXinPay, "微信"},
        };
        #endregion
    }
}
