using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车费订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFeeOrder : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付中心退款订单ID
        /// </summary>
        public string RefundOrderID { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 第三方车场ID
        /// </summary>
        [Obsolete]
        public long ThirdParkID { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ThirdParkCode { get; set; }

        /// <summary>
        /// 第三方支付的车场ID
        /// </summary>
        public string ThirdPayParkID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 支付人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 外部支付者ID
        /// </summary>
        public string OutUID { get; set; }

        /// <summary>
        /// 当前会员信息
        /// </summary>
        public ParkMemberInfo MemberInfo { get; set; }

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 磁卡/小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 车场停车费唯一ID
        /// </summary>
        public string FeeID { get; set; }

        /// <summary>
        /// 车场停车费附属ID add by wulefu 2018-03-09
        /// </summary>
        public string FeeAttachID { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 停车总费用 （分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 车场结算费用（分）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 使用的券码集合 (多个以逗号隔开)
        /// </summary>
        public string CouponCodes { get; set; }

        /// <summary>
        /// 使用的券名集合 (冗余字段，多个以逗号隔开)
        /// </summary>
        public string CouponNames { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        [Obsolete]
        public long CouponID { get; set; }

        /// <summary>
        /// 券抵扣的时间（分钟）
        /// </summary>
        public double CouponTimeOffset { get; set; }

        /// <summary>
        /// 券抵扣的金额（分）
        /// </summary>
        public double CouponAmountOffset { get; set; }

        /// <summary>
        /// 使用积分数
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分抵扣金额（分）
        /// </summary>
        public double BonusAmountOffset { get; set; }

        /// <summary>
        /// 积分抵扣时长（分钟）
        /// </summary>
        public double BonusTimeOffset { get; set; }

        /// <summary>
        /// 商场补贴ID
        /// </summary>
        public string MallAllowanceID { get; set; }

        /// <summary>
        /// 商场时间补贴（分钟）
        /// </summary>
        public double MallTimeOffset { get; set; }

        /// <summary>
        /// 商场现金补贴 (分）
        /// </summary>
        public double MallAmountOffset { get; set; }

        /// <summary>
        /// 会员权益ID
        /// </summary>
        public string MemberRightsID { get; set; }

        /// <summary>
        /// 会员权益
        /// </summary>
        public string MemberRights { get; set; }

        /// <summary>
        /// 会员权益抵扣时间（分钟）
        /// </summary>
        public double MemberRightTimeOffset { get; set; }

        /// <summary>
        /// 会员权益抵扣金额（分）
        /// </summary>
        public double MemberRightAmountOffset { get; set; }

        /// <summary>
        /// 第三方特权ID
        /// </summary>
        public string ThirdPrivilegeID { get; set; }

        /// <summary>
        /// 第三方优惠名称
        /// </summary>
        public string ThirdPrivilegeDescribe { get; set; }

        /// <summary>
        /// 第三方特权
        /// </summary>
        public string ThirdPrivileges { get; set; }

        /// <summary>
        /// 第三方特权抵扣时长（分钟）
        /// </summary>
        public double ThirdPrivilegeTimeOffset { get; set; }

        /// <summary>
        /// 第三方特权抵扣金额 （分）
        /// </summary>
        public double ThirdPrivilegeAmountOffset { get; set; }

        /// <summary>
        /// 总免费时长
        /// </summary>
        public double FreeMinutes { get; set; }

        /// <summary>
        /// 总免费时长的价值
        /// </summary>
        public double FreeMinutesValue { get; set; }

        /// <summary>
        /// 总免费金额
        /// </summary>
        public double FreeAmount { get; set; }

        // <summary>
        /// 总计费金额
        /// </summary>
        public double ChargeAmount { get; set; }

        /// <summary>
        /// 抵扣明细
        /// </summary>
        public List<DeductionDetail> DeductionDetails { get; set; }

        /// <summary>
        /// 已经支付过的金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 订单费用 - 包含停车费用 和 其他费用【计费费用】
        /// </summary>
        public double OrderPrice { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OutTime { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// eidt by wulefu 2018-04-18
        /// 把部分状态拆分到订单状态、退款状态中
        /// 以后支付状态只有已支付和未支付
        /// </summary>
        public PayOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 状态(待支付|1,已支付|2) add by wulefu 2018-05-03
        /// </summary>
        public PayOrderStatus PayStatus { get; set; }

        /// <summary>
        /// 订单状态 1|未支付，2|已支付，3|交易成功，4|交易失败 add by wulefu 2018-04-018
        /// </summary>
        public ParkOrderStatus ParkOrderStatus { get; set; }

        /// <summary>
        /// 退款状态 0|无需退款，1|退款中，2|已退款，3|退款失败 add by wulefu 2018-04-018 ，4|空 ，5|退款已申请
        /// </summary>
        public ParkRefundStatus ParkRefundStatus { get; set; }

        /// <summary>
        /// 退权益状态 0|无需退权益，1|退权益中，2|已退权益，3|退权益失败 add by wulefu 2018-04-018
        /// </summary>
        public ParkDiscountStatus ParkDiscountStatus { get; set; }

        /// <summary>
        /// 核销状态
        /// </summary>
        public VerifyStatus VerifyStatus { get; set; }

        /// <summary>
        /// 新版优惠核销失败字段
        /// </summary>
        public string VerifyFailRecord { get; set; }

        /// <summary>
        /// 通知车场状态
        /// </summary>
        public ExternCallStatus ExternCallStatus { get; set; }

        /// <summary>
        /// 支付宝订单同步状态
        /// </summary>
        public bool AliOrderSyncStatus { get; set; }

        /// <summary>
        /// 支付渠道  0|线上，1|线下,2|无感停车,3|无, 4|免停车费 edit by wulefu 2018-04-17
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 扩展（记录车场查费返回的一些数据）
        /// </summary>
        public string Extensions { get; set; }

        /// <summary>
        /// 车辆流水号(车辆在商场内全生命周期的唯一编号) add by wulefu 2018-04-17
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// 线下车场流水号
        /// </summary>
        public string ThirdSerialNumber { get; set; }

        /// <summary>
        /// 订单生成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 订单过期时间
        ///// </summary>
        //public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 订单最后一次更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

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
        /// 标准计费类型1
        /// </summary>
        public string StandardFeeRuleShowType1 { get; set; }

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
        /// 标准计费类型2
        /// </summary>
        public string StandardFeeRuleShowType2 { get; set; }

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
        /// 标准计费类型3
        /// </summary>
        public string StandardFeeRuleShowType3 { get; set; }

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
        /// 标准计费类型4
        /// </summary>
        public string StandardFeeRuleShowType4 { get; set; }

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
        /// 标准计费类型5
        /// </summary>
        public string StandardFeeRuleShowType5 { get; set; }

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
        /// 标准计费类型6
        /// </summary>
        public string StandardFeeRuleShowType6 { get; set; }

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
        /// 标准计费类型7
        /// </summary>
        public string StandardFeeRuleShowType7 { get; set; }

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
        /// 标准计费类型8
        /// </summary>
        public string StandardFeeRuleShowType8 { get; set; }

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
        /// 标准计费类型9
        /// </summary>
        public string StandardFeeRuleShowType9 { get; set; }
        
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
        /// <summary>
        /// 标准计费类型10
        /// </summary>
        public string StandardFeeRuleShowType10 { get; set; }
        #endregion

        #region 定制11-20列 备用字段
        /// <summary>
        /// 标准计费名称11
        /// </summary>
        public string CustomFeeName11 { get; set; }
        /// <summary>
        /// 标准计费ID集合11
        /// </summary>
        public string CustomFeeIDs11 { get; set; }
        /// <summary>
        /// 标准计费金额11
        /// </summary>
        public string CustomFeeAmountOffest11 { get; set; }
        /// <summary>
        /// 标准计费时长11
        /// </summary>
        public string CustomFeeTimeOffset11 { get; set; }
        /// <summary>
        /// 定制计费类型11
        /// </summary>
        public string CustomFeeRuleShowType11 { get; set; }

        /// <summary>
        /// 标准计费名称12
        /// </summary>
        public string CustomFeeName12 { get; set; }
        /// <summary>
        /// 标准计费ID集合12
        /// </summary>
        public string CustomFeeIDs12 { get; set; }
        /// <summary>
        /// 标准计费金额12
        /// </summary>
        public string CustomFeeAmountOffest12 { get; set; }
        /// <summary>
        /// 标准计费时长12
        /// </summary>
        public string CustomFeeTimeOffset12 { get; set; }
        /// <summary>
        /// 定制计费类型12
        /// </summary>
        public string CustomFeeRuleShowType12 { get; set; }

        /// <summary>
        /// 标准计费名称13
        /// </summary>
        public string CustomFeeName13 { get; set; }
        /// <summary>
        /// 标准计费ID集合13
        /// </summary>
        public string CustomFeeIDs13 { get; set; }
        /// <summary>
        /// 标准计费金额13
        /// </summary>
        public string CustomFeeAmountOffest13 { get; set; }
        /// <summary>
        /// 标准计费时长13
        /// </summary>
        public string CustomFeeTimeOffset13 { get; set; }
        /// <summary>
        /// 定制计费类型13
        /// </summary>
        public string CustomFeeRuleShowType13 { get; set; }

        /// <summary>
        /// 标准计费名称14
        /// </summary>
        public string CustomFeeName14 { get; set; }
        /// <summary>
        /// 标准计费ID集合14
        /// </summary>
        public string CustomFeeIDs14 { get; set; }
        /// <summary>
        /// 标准计费金额14
        /// </summary>
        public string CustomFeeAmountOffest14 { get; set; }
        /// <summary>
        /// 标准计费时长14
        /// </summary>
        public string CustomFeeTimeOffset14 { get; set; }
        /// <summary>
        /// 定制计费类型14
        /// </summary>
        public string CustomFeeRuleShowType14 { get; set; }

        /// <summary>
        /// 标准计费名称15
        /// </summary>
        public string CustomFeeName15 { get; set; }
        /// <summary>
        /// 标准计费ID集合15
        /// </summary>
        public string CustomFeeIDs15 { get; set; }
        /// <summary>
        /// 标准计费金额15
        /// </summary>
        public string CustomFeeAmountOffest15 { get; set; }
        /// <summary>
        /// 标准计费时长15
        /// </summary>
        public string CustomFeeTimeOffset15 { get; set; }
        /// <summary>
        /// 定制计费类型15
        /// </summary>
        public string CustomFeeRuleShowType15 { get; set; }

        /// <summary>
        /// 标准计费名称16
        /// </summary>
        public string CustomFeeName16 { get; set; }
        /// <summary>
        /// 标准计费ID集合16
        /// </summary>
        public string CustomFeeIDs16 { get; set; }
        /// <summary>
        /// 标准计费金额16
        /// </summary>
        public string CustomFeeAmountOffest16 { get; set; }
        /// <summary>
        /// 标准计费时长16
        /// </summary>
        public string CustomFeeTimeOffset16 { get; set; }
        /// <summary>
        /// 定制计费类型16
        /// </summary>
        public string CustomFeeRuleShowType16 { get; set; }

        /// <summary>
        /// 标准计费名称17
        /// </summary>
        public string CustomFeeName17 { get; set; }
        /// <summary>
        /// 标准计费ID集合17
        /// </summary>
        public string CustomFeeIDs17 { get; set; }
        /// <summary>
        /// 标准计费金额17
        /// </summary>
        public string CustomFeeAmountOffest17 { get; set; }
        /// <summary>
        /// 标准计费时长17
        /// </summary>
        public string CustomFeeTimeOffset17 { get; set; }
        /// <summary>
        /// 定制计费类型17
        /// </summary>
        public string CustomFeeRuleShowType17 { get; set; }

        /// <summary>
        /// 标准计费名称18
        /// </summary>
        public string CustomFeeName18 { get; set; }
        /// <summary>
        /// 标准计费ID集合18
        /// </summary>
        public string CustomFeeIDs18 { get; set; }
        /// <summary>
        /// 标准计费金额18
        /// </summary>
        public string CustomFeeAmountOffest18 { get; set; }
        /// <summary>
        /// 标准计费时长18
        /// </summary>
        public string CustomFeeTimeOffset18 { get; set; }
        /// <summary>
        /// 定制计费类型18
        /// </summary>
        public string CustomFeeRuleShowType18 { get; set; }

        /// <summary>
        /// 标准计费名称19
        /// </summary>
        public string CustomFeeName19 { get; set; }
        /// <summary>
        /// 标准计费ID集合19
        /// </summary>
        public string CustomFeeIDs19 { get; set; }
        /// <summary>
        /// 标准计费金额19
        /// </summary>
        public string CustomFeeAmountOffest19 { get; set; }
        /// <summary>
        /// 标准计费时长19
        /// </summary>
        public string CustomFeeTimeOffset19 { get; set; }
        /// <summary>
        /// 定制计费类型19
        /// </summary>
        public string CustomFeeRuleShowType19 { get; set; }

        /// <summary>
        /// 标准计费名称20
        /// </summary>
        public string CustomFeeName20 { get; set; }
        /// <summary>
        /// 标准计费ID集合20
        /// </summary>
        public string CustomFeeIDs20 { get; set; }
        /// <summary>
        /// 标准计费金额20
        /// </summary>
        public string CustomFeeAmountOffest20 { get; set; }
        /// <summary>
        /// 标准计费时长20
        /// </summary>
        public string CustomFeeTimeOffset20 { get; set; }
        /// <summary>
        /// 定制计费类型20
        /// </summary>
        public string CustomFeeRuleShowType20 { get; set; }
        #endregion

        /// <summary>
        /// 新版标识
        /// </summary>
        public int? NewVersion { get; set; }

        /// <summary>
        /// 总优惠金额 add by wulefu 2018-11-015
        /// </summary>
        public int TotalDiscount { get; set; }

        /// <summary>
        /// 服务商身份，微信为MC服务商账号授权OpenID，支付宝为支付宝身份，其他为空
        /// </summary>
        public string FWSIdentity { get; set; }

        /// <summary>
        /// UUID 未登录用户标识，从用户中心获取
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// UUID与UID 关联时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UUIDUpdateTime { get; set; }

        /// <summary>
        /// 订阅消息ID（前端微信小程序下方消息时候传入）
        /// </summary>
        public string AuthApplyId { get; set; }

        /// <summary>
        /// 支付中心实际支付应用ID
        /// </summary>
        public string PayCenterAppID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatesType? InvoiceStatus { get; set; }

        /// <summary>
        /// 输入车牌类型
        /// </summary>
        public int CarInputType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ParkFeeOrder()
        {
            ExternCallStatus = ExternCallStatus.NotCall;
            OrderStatus = PayOrderStatus.WaitPay;
            VerifyStatus = VerifyStatus.NotVerify;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            DeductionDetails = new List<DeductionDetail>();

            //add by wulefu 2018-04-19,拆分原订单状态
            ParkDiscountStatus = ParkDiscountStatus.None;
            ParkRefundStatus = ParkRefundStatus.None;
            ParkOrderStatus = ParkOrderStatus.WaitPay;
            PayStatus = PayOrderStatus.WaitPay;
        }
    }
}
