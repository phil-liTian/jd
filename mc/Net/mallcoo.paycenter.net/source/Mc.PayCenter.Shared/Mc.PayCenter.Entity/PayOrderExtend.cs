using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付单扩展字段
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayOrderExtend : IEntity<String>
    {
        /// <summary>
        /// key 支付单ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 支付中心交易流水号
        /// </summary>
        public string FlowId { get; set; }
        /// <summary>
        /// 原始支付单ID
        /// </summary>
        public string ReferPayOrderId { get; set; }
        /// <summary>
        /// 原始订单ID
        /// </summary>
        public string ReferOrderId { get; set; }
        /// <summary>
        /// 免密代扣重试次数
        /// </summary>
        public int ReferCount { get; set; }
        /// <summary>
        /// 各种应用系统个性化扩展信息序列化字符串
        /// </summary>
        public string ExtendString { get; set; }
        /// <summary>
        /// 享受的折扣信息
        /// </summary>
        public Dictionary<string, decimal> DiscountInfos { get; set; }
        /// <summary>
        /// 支付账号路由参数
        /// </summary>
        public Dictionary<string, string> RouteParams { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }
        /// <summary>
        /// 车场扩展信息
        /// </summary>
        public ParkingExtend ParkingExtend { get; set; }
        ///<summary>
        /// 是否仅支持平安付
        /// </summary>
        public bool AllowPaPayOnly { get; set; }
        /// <summary>
        /// 支付成功是否需要延迟通知应用系统
        /// </summary>
        public bool DelayNotify { get; set; }

        /// <summary>
        /// 小程序的AppId,补充支付中心结构
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 开始分账时间
        /// </summary>
        public DateTime BeginSharingTime { get; set; }

        /// <summary>
        /// 开始解冻时间
        /// </summary>
        public DateTime? UnfreezeTime { get; set; }

        /// <summary>
        /// 子订单收款商户数据
        /// </summary>
        [Obsolete]
        public string MchNo { get; set; }

        /// <summary>
        /// 子订单收款商户ID
        /// </summary>
        [Obsolete]
        public long MchId { get; set; }

        /// <summary>
        /// 分账店铺名称冗余
        /// </summary>
        [Obsolete]
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        [Obsolete]
        public long ShopId { get; set; }

        /// <summary>
        /// 是否可以进行解冻，当当前商品已经分账结束，请变更这个字段
        /// </summary>
        [Obsolete]
        public bool CanFinishSharing { get; set; }

        /// <summary>
        /// 此字段已经废弃，相关说明已经放到订单表中
        /// </summary>
        [Obsolete]
        public bool NeedShare { get; set; }

        /// <summary>
        /// 合并支付中心订单号
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 平台服务商Id
        /// </summary>
        public long SPAccountId { get; set; }

        /// <summary>
        /// 服务商的商户号，用来冗余
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 分期扩展字段
        /// </summary>
        public PlanExtend PlanExtend { get; set; }

        /// <summary>
        /// 商品扩展字段
        /// </summary>
        public GoodsExtend GoodsExtend { get; set; }

        /// <summary>
        /// 补差相关信息扩展字段，异步补差的时候，请填写这个字段
        /// </summary>
        public SubsidyExtend SubsidyExtend { get; set; }

        /// <summary>
        /// 分账相关扩展字段
        /// </summary>
        public SharingExtend SharingExtend { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 指定用户信息扩展字段
        /// </summary>
        public UserAuthExtend UserAuthExtend { get; set; }
        /// <summary>
        ///资金出境相关扩展字段
        /// </summary>
        public FundOverseaExtend FundOverseaExtend { get; set; }

        /// <summary>
        /// 优惠配置信息
        /// </summary>
        public GoodsTagExtend GoodsTagExtend { get; set; }

        /// <summary>
        /// 优惠使用状态
        /// </summary>
        public UsedFavourStatus UsedFavourStatus { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 此条不用于分账（通联支付分账业务所产生的用于支付环节的数据，直连支付渠道在通知回调时用到这条数据，不用于分账）
        /// </summary>
        public bool IgnoreSharingForAllIn { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PayOrderExtend()
        {

        }

    }


    /// <summary>
    /// GoodsTag相关信息扩展
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GoodsTagExtend
    {
        /// <summary>
        /// 优惠配置Id
        /// </summary>
        public long GoodsTagConfigId { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary>
        public string Guid { get; set; }

        /// <summary>
        /// GoodsTag
        /// </summary>
        public string GoodsTag { get; set; }
    }

    /// <summary>
    /// 商品相关信息扩展
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GoodsExtend
    {
        /// <summary>
        /// 商品类型，0实物 1虚拟
        /// </summary>
        public GoodsType GoodsType { get; set; }

        /// <summary>
        /// 支付场景,01 线上 02线下
        /// </summary>
        public TradeScene TradeScene { get; set; }
    }

    /// <summary>
    /// 分期扩展字段
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PlanExtend
    {
        /// <summary>
        /// 选中的分期
        /// </summary>
        public int SelectPlan { get; set; }

        /// <summary>
        /// 是否商户贴息
        /// </summary>
        public bool MerchantFee { get; set; }
    }

    /// <summary>
    /// 分账相关信息，注意这个字段可能是null，需要额外进行处理
    /// 注意这个地方只是基础字段，详细的分账数据在profitSharingOrder表中
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingExtend
    {
        /// <summary>
        /// 是否要进行分账
        /// </summary>
        public bool NeedShare { get; set; }

        /// <summary>
        /// 是否要冻结
        /// </summary>
        public bool NeedFreeze { get; set; }

        /// <summary>
        /// 是否可以进行解冻，当当前商品已经分账结束，请变更这个字段
        /// </summary>
        public bool CanFinishSharing { get; set; }

        /// <summary>
        /// 分账商户ID
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账商户ID
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 分账店铺名称冗余
        /// </summary>
        public string ShopName { get; set; }

        #region 分账增加字段
        /// <summary>
        /// 是否可以进行分账
        /// </summary>
        public bool CanBeginSharing { get; set; }

        /// <summary>
        /// 分账信息
        /// </summary>
        public List<SharingProfitData> SharingData { get; set; }
        /// <summary>
        /// 是否要异步分账
        /// </summary>
        public bool NeedAsyncShare { get; set; }

        /// <summary>
        /// 部分冻结：是否要收款解冻
        /// </summary>
        public bool ShopPaymentUnFreeze { get; set; }

        /// <summary>
        /// 部分冻结 ：是否要抽佣解冻
        /// </summary>
        public bool CommissionUnFreeze { get; set; }

        #endregion


    }

    /// <summary>
    /// 分账信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitData
    {
        /// <summary>
        /// 分账商户ID
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账商户ID
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 分账店铺名称冗余
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 分账描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public ProfitShareType Type { get; set; }
        /// <summary>
        /// 需要分账金额
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 分账业务单号
        /// </summary>
        public string ShareOrderNo { get; set; }
    }




    /// <summary>
    /// 这个字段里面临时保存补差相关数据，注意这个字段可能是null，需要额外进行处理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyExtend
    {
        /// <summary>
        /// 是否要补差
        /// </summary>
        public bool NeedSubsidy { get; set; }

        /// <summary>
        /// 是否要冻结
        /// </summary>
        public bool SubsidyUnFreeze { get; set; }

        /// <summary>
        /// 这个字段未来可能用一个枚举标识，不同的可补差状态
        /// </summary>
        public SubsidyDataStatus SubsidyDataStatus { get; set; }

        /// <summary>
        /// 需要补差的金额，单位分
        /// </summary>
        public long SubsidyAmount { get; set; }

        /// <summary>
        /// 剩余补差金额，单位分
        /// </summary>
        public long SubsidyReturnableAmonut { get; set; }

        /// <summary>
        /// 补差描述
        /// </summary>
        public string SubsidyDescription { get; set; }

        /// <summary>
        /// 补差金额来源业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

        /// <summary>
        /// 目前使用资金平台
        /// </summary>
        public SubsidyPlatform SubsidyPlatform { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ParkingExtend
    {
        /// <summary>
        /// 允许支付宝免密支付
        /// </summary>
        public bool AllowNoSecPay { get; set; }
        /// <summary>
        /// 允许微信免密支付
        /// </summary>
        public bool AllowWxNosecPay { get; set; }

        /// <summary>
        /// 是否能使用微信免密支付
        /// </summary>
        public bool CanUseWxSecPay { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNumber { get; set; }
        /// <summary>
        /// 猫酷车场ID或车场名称
        /// </summary>
        public string OutParkingId { get; set; }
        /// <summary>
        /// 第三方车场ID
        /// </summary>
        public string ParkingId { get; set; }
        /// <summary>
        /// 计费时长
        /// </summary>
        public int ChargingTime { get; set; }
        /// <summary>
        /// 允许招行无感停车
        /// </summary>
        public bool AllowCmbNoSecPay { get; set; }

        /// <summary>
        /// 允许京东无感停车
        /// </summary>
        public bool AllowJdNoSecPay { get; set; }

        /// <summary>
        /// 京东代扣协议号
        /// </summary>
        public string JdNoSecAgrNo { get; set; }

        /// <summary>
        /// 停车地点
        /// </summary>
        public string ParkPlace { get; set; }
        /// <summary>
        /// 允许微信支付分免密支付
        /// </summary>
        public bool AllowWxPointNosecPay { get; set; }
        /// <summary>
        /// 是否能使用微信支付分免密支付
        /// </summary>
        public bool CanUseWxPointNosecPay { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateColor { get; set; }
        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkingName { get; set; }
        /// <summary>
        /// 停车场设备id
        /// </summary>
        public string DeviceId { get; set; }
        /// <summary>
        /// 停车入场Id
        /// </summary>
        public string ParkingEntryId { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 支付宝进场流水号
        /// </summary>
        public string AliSerialNo { get; set; }
        /// <summary>
        /// 猫酷车牌颜色，后续车牌颜色统一使用这个字段
        /// </summary>
        public PlateColorType PlateColorType { get; set; }
        /// <summary>
        /// 车场停车费唯一ID，线下停车场Id，如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public string FeeID { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟），如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public int DelayTime { get; set; }
    }


    /// <summary>
    /// 用户身份信息扩展字段
    /// </summary>
    public class UserAuthExtend
    {
        /// <summary>
        /// 是否验证用户身份
        /// </summary>
        public bool CheckUserAuth { get; set; }

        /// <summary>
        /// 用户真实姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 身份证Id
        /// </summary>
        public string IdCardNo { get; set; }
    }

    /// <summary>
    /// 资金出境信息扩展字段
    /// </summary>
    public class FundOverseaExtend
    {
        /// <summary>
        /// 需要出境
        /// </summary>
        public bool NeedFundOversea { get; set; }
    }
}
