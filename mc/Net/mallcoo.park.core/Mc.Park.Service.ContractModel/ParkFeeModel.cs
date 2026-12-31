using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 车费
    /// </summary>
    public class ParkFeeModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车场电话
        /// </summary>
        public string ParkTel { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 车牌号或者小票号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总金额  （车场返回）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次需要支付金额（车场返回）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        ///  应付金额
        /// </summary>
        public double NeedPayAmount { get; set; }

        /// <summary>
        ///  已付金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 线下优惠描述
        /// </summary>
        public string OfflineDedection { get; set; }

        /// <summary>
        /// 是否支持积分支付
        /// </summary>
        public bool IsSupportBonus { get; set; }

        /// <summary>
        /// 是否支持券支付
        /// </summary>
        public bool IsSupportCoupons { get; set; }

        /// <summary>
        /// 积分使用提示
        /// </summary>
        public string BonusMsg { get; set; }

        /// <summary>
        /// 积分错误提示
        /// </summary>
        public string BonusTip { get; set; }

        /// <summary>
        /// 积分抵扣（积分）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分抵扣（金额）
        /// </summary>
        public double BonusOffsetAmount { get; set; }

        /// <summary>
        /// 积分抵扣（时长）
        /// </summary>
        public double BonusOffsetTime { get; set; }

        ///// <summary>
        ///// 商场补贴类型
        ///// </summary>
        //public int MallAllowanceType { get; set; }

        /// <summary>
        /// 停车券码
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 停车券名（冗余字段用于快照页）
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券抵扣的时间（分钟）
        /// </summary>
        public double CouponTimeOffset { get; set; }

        /// <summary>
        /// 券抵扣的金额（分）
        /// </summary>
        public double CouponAmountOffset { get; set; }

        /// <summary>
        /// 会员权益
        /// </summary>
        public string MemberRights { get; set; }

        /// <summary>
        /// 会员权益金额
        /// </summary>
        public double MemberRightAmount { get; set; }

        /// <summary>
        /// 会员权益时长
        /// </summary>
        public double MemberRightTime { get; set; }

        /// <summary>
        /// 第三方特权描述
        /// </summary>
        public string ThirdPrivilegeDescribe { get; set; }

        /// <summary>
        /// 第三方特权
        /// </summary>
        public string ThirdPrivileges { get; set; }

        /// <summary>
        /// 第三方特权金额
        /// </summary>
        public double ThirdPrivilegesAmount { get; set; }

        /// <summary>
        /// 第三方特权时长
        /// </summary>
        public double ThirdPrivilegesTime { get; set; }

        /// <summary>
        /// 商场补贴金额
        /// </summary>
        public double MallAllowanceAmount { get; set; }

        /// <summary>
        /// 商场补贴时长
        /// </summary>
        public double MallAllowanceTime { get; set; }

        /// <summary>
        /// 是否接入支付中心
        /// </summary>
        public bool IsAccessPC { get; set; }

        /// <summary>
        /// 注册引导语
        /// </summary>
        public string RigsterGuide { get; set; }

        /// <summary>
        /// 用户卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 待支付订单ID
        /// </summary>
        public long WaitPayOrderId { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpireTime { get; set; }

        /// <summary>
        /// 积分抵扣时长字典（client展示列表）
        /// key:积分数  value：时长
        /// </summary>
        public Dictionary<string, double> DicBonusConvertTime { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X时长(0：分钟|1：小时)
        /// </summary>
        public int NewBonusConvertTimeUnit { get; set; }

        /// <summary>
        /// 积分抵扣类型 0|积分抵扣金额  1|积分抵扣时长
        /// </summary>
        public int DeductionType { get; set; }

        /// <summary>
        /// 免费离场时间
        /// </summary>
        public double DelayTime { get; set; }

        /// <summary>
        /// 时间优惠 add by wulefu 2018-03-05
        /// </summary>
        public double? TimeDiscount { get; set; }

        /// <summary>
        /// 是否使用权益开关
        /// </summary>
        public bool IsUseRights { get; set; }

        public string parkCode { get; set; }

        public int CarInputType { get; set; }

        #region 标准计费1-10列 备用字段
        /// <summary>
        /// 标准计费名称1
        /// </summary>
        public string StandardFeeName1 { get; set; }
        /// <summary>
        /// 标准计费ID集合1
        /// </summary>
        public string StandardFeeIDs1 { get; set; }
        /// <summary>
        /// 标准计费金额1
        /// </summary>
        public string StandardFeeAmountOffest1 { get; set; }
        /// <summary>
        /// 标准计费时长1
        /// </summary>
        public string StandardFeeTimeOffset1 { get; set; }


        /// <summary>
        /// 标准计费名称2
        /// </summary>
        public string StandardFeeName2 { get; set; }
        /// <summary>
        /// 标准计费ID集合2
        /// </summary>
        public string StandardFeeIDs2 { get; set; }
        /// <summary>
        /// 标准计费金额2
        /// </summary>
        public string StandardFeeAmountOffest2 { get; set; }
        /// <summary>
        /// 标准计费时长2
        /// </summary>
        public string StandardFeeTimeOffset2 { get; set; }

        /// <summary>
        /// 标准计费名称3
        /// </summary>
        public string StandardFeeName3 { get; set; }
        /// <summary>
        /// 标准计费ID集合3
        /// </summary>
        public string StandardFeeIDs3 { get; set; }
        /// <summary>
        /// 标准计费金额3
        /// </summary>
        public string StandardFeeAmountOffest3 { get; set; }
        /// <summary>
        /// 标准计费时长3
        /// </summary>
        public string StandardFeeTimeOffset3 { get; set; }

        /// <summary>
        /// 标准计费名称4
        /// </summary>
        public string StandardFeeName4 { get; set; }
        /// <summary>
        /// 标准计费ID集合4
        /// </summary>
        public string StandardFeeIDs4 { get; set; }
        /// <summary>
        /// 标准计费金额4
        /// </summary>
        public string StandardFeeAmountOffest4 { get; set; }
        /// <summary>
        /// 标准计费时长4
        /// </summary>
        public string StandardFeeTimeOffset4 { get; set; }

        /// <summary>
        /// 标准计费名称5
        /// </summary>
        public string StandardFeeName5 { get; set; }
        /// <summary>
        /// 标准计费ID集合5
        /// </summary>
        public string StandardFeeIDs5 { get; set; }
        /// <summary>
        /// 标准计费金额5
        /// </summary>
        public string StandardFeeAmountOffest5 { get; set; }
        /// <summary>
        /// 标准计费时长5
        /// </summary>
        public string StandardFeeTimeOffset5 { get; set; }

        /// <summary>
        /// 标准计费名称6
        /// </summary>
        public string StandardFeeName6 { get; set; }
        /// <summary>
        /// 标准计费ID集合6
        /// </summary>
        public string StandardFeeIDs6 { get; set; }
        /// <summary>
        /// 标准计费金额6
        /// </summary>
        public string StandardFeeAmountOffest6 { get; set; }
        /// <summary>
        /// 标准计费时长6
        /// </summary>
        public string StandardFeeTimeOffset6 { get; set; }

        /// <summary>
        /// 标准计费名称7
        /// </summary>
        public string StandardFeeName7 { get; set; }
        /// <summary>
        /// 标准计费ID集合7
        /// </summary>
        public string StandardFeeIDs7 { get; set; }
        /// <summary>
        /// 标准计费金额7
        /// </summary>
        public string StandardFeeAmountOffest7 { get; set; }
        /// <summary>
        /// 标准计费时长7
        /// </summary>
        public string StandardFeeTimeOffset7 { get; set; }

        /// <summary>
        /// 标准计费名称8
        /// </summary>
        public string StandardFeeName8 { get; set; }
        /// <summary>
        /// 标准计费ID集合8
        /// </summary>
        public string StandardFeeIDs8 { get; set; }
        /// <summary>
        /// 标准计费金额8
        /// </summary>
        public string StandardFeeAmountOffest8 { get; set; }
        /// <summary>
        /// 标准计费时长8
        /// </summary>
        public string StandardFeeTimeOffset8 { get; set; }

        /// <summary>
        /// 标准计费名称9
        /// </summary>
        public string StandardFeeName9 { get; set; }
        /// <summary>
        /// 标准计费ID集合9
        /// </summary>
        public string StandardFeeIDs9 { get; set; }
        /// <summary>
        /// 标准计费金额9
        /// </summary>
        public string StandardFeeAmountOffest9 { get; set; }
        /// <summary>
        /// 标准计费时长9
        /// </summary>
        public string StandardFeeTimeOffset9 { get; set; }

        /// <summary>
        /// 标准计费名称10
        /// </summary>
        public string StandardFeeName10 { get; set; }
        /// <summary>
        /// 标准计费ID集合10
        /// </summary>
        public string StandardFeeIDs10 { get; set; }
        /// <summary>
        /// 标准计费金额10
        /// </summary>
        public string StandardFeeAmountOffest10 { get; set; }
        /// <summary>
        /// 标准计费时长10
        /// </summary>
        public string StandardFeeTimeOffset10 { get; set; }
        #endregion

        #region 定制11-20列 备用字段
        /// <summary>
        /// 标准计费名称1
        /// </summary>
        public string CustomFeeName1 { get; set; }
        /// <summary>
        /// 标准计费ID集合1
        /// </summary>
        public string CustomFeeIDs1 { get; set; }
        /// <summary>
        /// 标准计费金额1
        /// </summary>
        public string CustomFeeAmountOffest1 { get; set; }
        /// <summary>
        /// 标准计费时长1
        /// </summary>
        public string CustomFeeTimeOffset1 { get; set; }

        /// <summary>
        /// 标准计费名称2
        /// </summary>
        public string CustomFeeName2 { get; set; }
        /// <summary>
        /// 标准计费ID集合2
        /// </summary>
        public string CustomFeeIDs2 { get; set; }
        /// <summary>
        /// 标准计费金额2
        /// </summary>
        public string CustomFeeAmountOffest2 { get; set; }
        /// <summary>
        /// 标准计费时长2
        /// </summary>
        public string CustomFeeTimeOffset2 { get; set; }


        /// <summary>
        /// 标准计费名称3
        /// </summary>
        public string CustomFeeName3 { get; set; }
        /// <summary>
        /// 标准计费ID集合3
        /// </summary>
        public string CustomFeeIDs3 { get; set; }
        /// <summary>
        /// 标准计费金额3
        /// </summary>
        public string CustomFeeAmountOffest3 { get; set; }
        /// <summary>
        /// 标准计费时长3
        /// </summary>
        public string CustomFeeTimeOffset3 { get; set; }


        /// <summary>
        /// 标准计费名称4
        /// </summary>
        public string CustomFeeName4 { get; set; }
        /// <summary>
        /// 标准计费ID集合4
        /// </summary>
        public string CustomFeeIDs4 { get; set; }
        /// <summary>
        /// 标准计费金额4
        /// </summary>
        public string CustomFeeAmountOffest4 { get; set; }
        /// <summary>
        /// 标准计费时长4
        /// </summary>
        public string CustomFeeTimeOffset4 { get; set; }


        /// <summary>
        /// 标准计费名称5
        /// </summary>
        public string CustomFeeName5 { get; set; }
        /// <summary>
        /// 标准计费ID集合5
        /// </summary>
        public string CustomFeeIDs5 { get; set; }
        /// <summary>
        /// 标准计费金额5
        /// </summary>
        public string CustomFeeAmountOffest5 { get; set; }
        /// <summary>
        /// 标准计费时长5
        /// </summary>
        public string CustomFeeTimeOffset5 { get; set; }


        /// <summary>
        /// 标准计费名称6
        /// </summary>
        public string CustomFeeName6 { get; set; }
        /// <summary>
        /// 标准计费ID集合6
        /// </summary>
        public string CustomFeeIDs6 { get; set; }
        /// <summary>
        /// 标准计费金额6
        /// </summary>
        public string CustomFeeAmountOffest6 { get; set; }
        /// <summary>
        /// 标准计费时长6
        /// </summary>
        public string CustomFeeTimeOffset6 { get; set; }


        /// <summary>
        /// 标准计费名称7
        /// </summary>
        public string CustomFeeName7 { get; set; }
        /// <summary>
        /// 标准计费ID集合7
        /// </summary>
        public string CustomFeeIDs7 { get; set; }
        /// <summary>
        /// 标准计费金额7
        /// </summary>
        public string CustomFeeAmountOffest7 { get; set; }
        /// <summary>
        /// 标准计费时长7
        /// </summary>
        public string CustomFeeTimeOffset7 { get; set; }


        /// <summary>
        /// 标准计费名称8
        /// </summary>
        public string CustomFeeName8 { get; set; }
        /// <summary>
        /// 标准计费ID集合8
        /// </summary>
        public string CustomFeeIDs8 { get; set; }
        /// <summary>
        /// 标准计费金额8
        /// </summary>
        public string CustomFeeAmountOffest8 { get; set; }
        /// <summary>
        /// 标准计费时长8
        /// </summary>
        public string CustomFeeTimeOffset8 { get; set; }


        /// <summary>
        /// 标准计费名称9
        /// </summary>
        public string CustomFeeName9 { get; set; }
        /// <summary>
        /// 标准计费ID集合9
        /// </summary>
        public string CustomFeeIDs9 { get; set; }
        /// <summary>
        /// 标准计费金额9
        /// </summary>
        public string CustomFeeAmountOffest9 { get; set; }
        /// <summary>
        /// 标准计费时长9
        /// </summary>
        public string CustomFeeTimeOffset9 { get; set; }


        /// <summary>
        /// 标准计费名称10
        /// </summary>
        public string CustomFeeName10 { get; set; }
        /// <summary>
        /// 标准计费ID集合10
        /// </summary>
        public string CustomFeeIDs10 { get; set; }
        /// <summary>
        /// 标准计费金额10
        /// </summary>
        public string CustomFeeAmountOffest10 { get; set; }
        /// <summary>
        /// 标准计费时长10
        /// </summary>
        public string CustomFeeTimeOffset10 { get; set; }

        #endregion
    }

    public class GetParkFeeRequest : RequestModel,ISearchKey
    {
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

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetParkFeeResponse : ResponseModel<ParkFeeModel>
    {

    }

    public class ThirdParkModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string Token { get; set; }
    }


    public class GetThirdParkModelResponse : ResponseModel<ThirdParkModel>
    {

    }

    public class SetParkFeeRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public string OpenId { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string FeeID { get; set; }

        public string EntryTime { get; set; }

        public int ParkingMinutes { get; set; }

        public double OrderPrice { get; set; }

        public int PayType { get; set; }

        public string Extensions { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class SetParkFeeResponse : ResponseModel<ParkFeeModel>
    {

    }

    public class AddParkingFeeDataAfterPayedRequest : RequestModel
    {
        public long MallID { get; set; }
        
        public long ParkID { get; set; }

        public string PlateNo { get; set; }

        /// <summary>
        /// 已支付的订单金额
        /// </summary>
        public double PayedOrderPrice { get; set; }
        public DateTime PayedTime { get; set; }

        public double TotalFee { get; set; }

        /// <summary>
        /// 再次查费待付金额
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 再次查费优惠金额
        /// </summary>
        public double FreeAmount { get; set; }

    }

    //public class ParkFeeOpenModel
    //{
    //    /// <summary>
    //    /// 停车场ID
    //    /// </summary>
    //    public long ParkID { get; set; }

    //    /// <summary>
    //    /// 停车费名称
    //    /// </summary>
    //    public string ParkName { get; set; }

    //    /// <summary>
    //    /// 缴费查询方式 (0:输入车牌号，1:磁卡，2:二维码小票，3:条形码小票)
    //    /// </summary>
    //    public int PayType { get; set; }

    //    /// <summary>
    //    /// 车牌号或者小票号
    //    /// </summary>
    //    public string PlateNo { get; set; }

    //    /// <summary>
    //    /// 小票号
    //    /// </summary>
    //    public string Barcode { get; set; }

    //    /// <summary>
    //    /// 入场时间
    //    /// </summary>
    //    public string EntryTime { get; set; }

    //    /// <summary>
    //    /// 停车时长
    //    /// </summary>
    //    public int ParkingMinutes { get; set; }

    //    /// <summary>
    //    /// 总金额  （车场返回）
    //    /// </summary>
    //    public double ParkingTotalFee { get; set; }

    //    /// <summary>
    //    /// 本次需要支付金额（车场返回）
    //    /// </summary>
    //    public double ParkingFee { get; set; }

    //    /// <summary>
    //    ///  已付金额
    //    /// </summary>
    //    public double PaidAmount { get; set; }
    //}

    //public class GetParkFeeOpenResponse : ResponseModel<ParkFeeOpenModel>
    //{

    //}
}
