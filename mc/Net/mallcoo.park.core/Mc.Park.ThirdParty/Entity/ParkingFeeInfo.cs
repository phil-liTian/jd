using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 停车费信息
    /// </summary>
    public class ParkingFeeInfo
    {
        #region 未使用
        /// <summary>
        /// 停车场ID
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车费名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 企业号
        /// </summary>
        public string LtdCode { get; set; }

        /// <summary>
        /// 第三方交易号
        /// </summary>
        public string TradeId { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 入场图片
        /// </summary>
        public string EntryPhoto { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime LeavelTime { get; set; }

        /// <summary>
        /// 费用精算起始时间
        /// </summary>
        public DateTime FeeStartTime { get; set; }

        /// <summary>
        /// 费用精算截止时间
        /// </summary>
        public DateTime FeeEndTime { get; set; }

        /// <summary>
        /// 计费时长（分钟）
        /// </summary>
        public int ChargingMinutes { get; set; }

        /// <summary>
        /// 在线折扣
        /// </summary>
        public double OnlineDiscount { get; set; }

        /// <summary>
        /// 在线折扣(金额)
        /// </summary>
        public double OnlineDiscountOffset { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        public int MemberLevel { get; set; }

        /// <summary>
        /// 会员减免金额
        /// </summary>
        public float MemberRights { get; set; }

        /// <summary>
        /// 停车券抵扣金额
        /// </summary>
        public float CouponOffset { get; set; }

        /// <summary>
        /// 抵扣金额上限
        /// </summary>
        public double MaxDiscount { get; set; }

        /// <summary>
        /// 会员拥有的积分
        /// </summary>
        public double MemberTotalBonus { get; set; }

        /// <summary>
        /// 本次付款抵扣金额，所需要的积分数
        /// </summary>
        public double NeedUsedBonus { get; set; }

        /// <summary>
        /// 积分规则列表
        /// </summary>
        public List<BonusRule> Rules { get; set; }

        /// <summary>
        /// 支付方式 0：首次支付|1：超时补费
        /// </summary>
        public int FeeType { get; set; }

        /// <summary>
        /// 收费后允许延时出场的时间限制（分钟）
        /// </summary>
        public int DelayTime { get; set; }

        /// <summary>
        /// 标准收费
        /// </summary>
        public string ChargingCar { get; set; }

        /// <summary>
        /// 当前有效优惠金额
        /// </summary>
        public double CurrFavMoney { get; set; }

        /// <summary>
        /// 当前有效优惠券时间
        /// </summary>
        public int CurrFavTime { get; set; }

        /// <summary>
        /// 该卡目前所含能用的优惠金额
        /// </summary>
        public double FavMoney { get; set; }

        /// <summary>
        /// 该卡目前所含能用的优惠时间
        /// </summary>
        public int FavTime { get; set; } 
        #endregion

        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车场流水号
        /// </summary>
        public string FeeId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 停车时长（分钟）
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总车费（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 还需支付金额（分）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        public double NeedPayAmount
        {
            get
            {
                var needPayAmount = (double)((decimal)ParkingFee - (decimal)FreeAmount);
                return needPayAmount < (double)0 ? (double)0 : needPayAmount;
            }
        }

        /// <summary>
        /// 已经支付过的金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 线下优惠描述
        /// </summary>
        public string OfflineDeduction { get; set; }

        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double FreeAmount { get; set; }

        /// <summary>
        /// 车场停车费附属ID add by wulefu 2018-03-09
        /// </summary>
        public string FeeAttachID { get; set; }

    }

    /// <summary>
    /// 积分规则（商场返回）
    /// </summary>
    public class BonusRule
    {
        /// <summary>
        /// 积分
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 积分价值
        /// </summary>
        public double BonusOffset { get; set; }
    }
}

