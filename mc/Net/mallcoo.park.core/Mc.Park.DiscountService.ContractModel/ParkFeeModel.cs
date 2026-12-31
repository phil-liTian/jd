using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.ContractModel
{
    public class GetParkFeeV3Request : RequestModel,ISearchKey
    {
        public string timetip { get; set; }

        public long MallID { get; set; }

        public long ParkID { get; set; }

        public string OpenId { get; set; }

        public string CardNo { get; set; }

        public string Mobile { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string CouponID { get; set; }

        public string CouponName { get; set; }

        public bool IsUseBonus { get; set; }

        public bool IsUseMallAllowance { get; set; }

        public bool IsVerifyWaitPay { get; set; }

        public bool IsUseVipRights { get; set; }

        public bool IsUseOtherRights { get; set; }

        public int PayType { get; set; }

        public double ChooseBonus { get; set; }

        //add by wulefu 2018-02-05
        public long UID { get; set; }

        //add by wulefu 2018-02-25
        public string otherCouponCodes { get; set; }

        //add by wulefu 2018-02-25
        public double otherCouponValue { get; set; }

        public int FreeMinutes { get; set; }

        public double FreeAmount { get; set; }

        /// <summary>
        /// 订单id 快照页使用
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 轻用户ID
        /// </summary>
        public string UUID { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetParkFeeV3Model
    {
        public string timetip { get; set; }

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

        ///// <summary>
        ///// 积分规则列表
        ///// </summary>
        //public List<BonusRule> Rules { get; set; }

        /// <summary>
        /// 支付方式 0：首次支付|1：超时补费
        /// </summary>
        public int FeeType { get; set; }

        /// <summary>
        /// 收费后允许延时出场的时间限制（分钟）
        /// </summary>
        public double DelayTime { get; set; }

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
        /// 优惠总时长
        /// </summary>
        public int FreeMinutes { get; set; }

        /// <summary>
        /// 车场停车费附属ID add by wulefu 2018-03-09
        /// </summary>
        public string FeeAttachID { get; set; }

        public List<RightsModel> RightsModelList { get; set; }


        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpireTime { get; set; }
        /// <summary>
        /// 截止日期
        /// </summary>
        public string ExpireDate { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string ParkTel { get; set; }

        public string Extension { get; set; }

        public string CreateTime { get; set; }
        /// <summary>
        /// 订单费用 - 包含停车费用 和 其他费用【计费费用】
        /// </summary>
        public double OrderPrice { get; set; }
        // <summary>
        /// 总计费金额
        /// </summary>
        public double ChargeAmount { get; set; }
    }

    public class GetParkFeeV3Response : ResponseModel<GetParkFeeV3Model>
    {
    }


    public class PayParkFeeV3Request : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public long UID { get; set; }

        public string OpenId { get; set; }

        public string CardNo { get; set; }

        public string Mobile { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string CouponID { get; set; }

        public string CouponName { get; set; }

        public bool IsUseBonus { get; set; }

        public bool IsUseMallAllowance { get; set; }

        public bool IsUseVipRights { get; set; }

        public bool IsUseOtherRights { get; set; }

        public int PayType { get; set; }

        public long OrderID { get; set; }

        public string ReturnUrl { get; set; }

        public double ChooseBonus { get; set; }

        public string otherCouponCodes { get; set; }

        public double otherCouponValue { get; set; }

        public int FreeMinutes { get; set; }

        public double FreeAmount { get; set; }
        /// <summary>
        /// 计费总金额
        /// </summary>
        public double ChargeAmount { get; set; }

        public double OrderPrice { get; set; }

        public List<RightsModel> RightsModelList { get; set; }

        public string MCOpenId { get; set; }

        public string UUID { get; set; }

        public string AuthApplyId { get; set; }

        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{PlateNo}_{UUID}_{UID}";
        }
    }

    public class PayParkFeeV3Model
    {
        public long OrderID { get; set; }

        public string PayOrderId { get; set; }
    }

    public class PayParkFeeV3Response : ResponseModel<PayParkFeeV3Model>
    {

    }

}
