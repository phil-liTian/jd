using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    #region 卡券模板信息实体

    /// <summary>
    /// 卡券模板信息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherRule : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public const string CVRID = "CVRID";

        ///// <summary>
        ///// 最多领取数量
        ///// </summary>
        //public const string EPMaxReceive = "EPMaxReceive";

        /// <summary>
        /// 微信减少库存失败数量
        /// </summary>
        public const string WXDEC = "WXDEC";

        #endregion

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 券Icon图
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 卡券颜色
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public string Color { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImage { get; set; }

        /// <summary>
        /// 图文介绍
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public List<GraphicDesc> GraphicDescList { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 商务服务集合
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public List<long> BusineServiceList { get; set; }

        /// <summary>
        /// 入口集合
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public List<Entrance> EntranceList { get; set; }

        #region 券有效期

        /// <summary>
        /// 有效期是否为空[true:没有有效期;false:有有效期]
        /// </summary>
        [Obsolete("使用IndateType代替（老数据：IndateType.Empty）")]
        public bool IsEmptyValidityDate { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        [Obsolete("使用IndateType代替（老数据：true为IndateType.Fixed，false为IndateType.RelativeDays）")]
        public bool IsFixedDate { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateEnd { get; set; }
        #endregion

        #region 相对有效期【多少天】【IndateType.RelativeDays】
        /// <summary>
        /// 延后生效天数
        /// </summary>
        public int DelayEffectiveDays { get; set; }

        /// <summary>
        /// 延后生效天数的时分秒
        /// </summary>
        public TimeSpan DelayEffectiveTime { get; set; }

        /// <summary>
        /// 有效天数
        /// </summary>
        public int EffectiveDays { get; set; }

        /// <summary>
        /// 有效天数的时分秒
        /// </summary>
        public TimeSpan EffectiveTime { get; set; }
        #endregion

        #region 相对有效期【年、月、周】【IndateType.RelativeCycle】
        /// <summary>
        /// 相对有效期周期类别
        /// </summary>
        public DateCycleType DateCycleType { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 是否为全部时段可用【废弃】
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public bool IsAllTime { get; set; }

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 用户是否可以分享领券链接
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public bool IsShareLQLink { get; set; }

        /// <summary>
        /// 用户领券后是否可以转赠其他好友
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public bool IsDonationUser { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商场集合（核销商场）
        /// </summary>
        public List<JoinMall> JoinMallList { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 是否开启口令验证[如果启用了微信券体系，没有此选项]
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 操作提示
        /// </summary>
        public string OperationTips { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 商场ID【商场券或集团分配至商场券有值】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名【商场券或集团分配至商场券有值】
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场Logo【商场券有值】
        /// </summary>
        public string MallLogo { get; set; }

        #region 停车券专用字段

        /// <summary>
        /// 抵用金额(元)
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)
        /// </summary>
        public long InsteadTime { get; set; }

        /// <summary>
        /// 适用时段[开始](选择了抵扣停车时长才有这个选项)【废弃】
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束](选择了抵扣停车时长才有这个选项)【废弃】
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public TimeSpan TimeEnd { get; set; }

        #endregion

        #region 创建及修改基本信息
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
        #endregion

        /// <summary>
        /// 微信审核状态
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public CheckState WXCheckState { get; set; }

        /// <summary>
        /// 微信减少库存失败数量
        /// </summary>
        [Obsolete("没用了，可以删除")]
        [BsonElement(WXDEC)]
        public int WXDeleteErrorCount { get; set; }

        /// <summary>
        /// 兑换说明
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string YouHuiInfo { get; set; }

        /// <summary>
        /// 微信card_id
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public string WXCardID { get; set; }

        /// <summary>
        /// 单张补贴【元】
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 是否支持优惠金额补差
        /// true：支持，否则不支持
        /// </summary>
        public bool IsCompensation { get; set; }

        /// <summary>
        /// 是否开启按补贴比例配置补差
        /// true：开启，false：关闭
        /// </summary>
        public bool IsCompenScale { get; set; }

        /// <summary>
        /// 展示类型
        /// </summary>
        public CouponShowType ShowType { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        #region 券适用业务
        /// <summary>
        /// 是否全部业务都支持（true：全部业务都支持核销）
        /// </summary>
        public bool IsAllApplyBusiness { get; set; }

        /// <summary>
        /// 支持核销的业务渠道集合
        /// </summary>
        public List<CouponChangeChannelV2> ApplyChannelList { get; set; }
        #endregion

        /// <summary>
        /// 核销商户版本ID
        /// </summary>
        public long VerifiRuleVersionID { get; set; }

        #region 集团相关信息
        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 集团券模板编号【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public string GroupRuleNo { get; set; }
        #endregion

        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠（true：支持，false：不支持）
        /// </summary>
        public bool IsDonation { get; set; }

        /// <summary>
        /// 可转赠次数
        /// </summary>
        public int DonationCount { get; set; }
        #endregion

        #region 商户相关信息
        /// <summary>
        /// 商户ID【商家券有值】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户券模板ID【仅商户赠与商场的券模板此列有值】
        /// </summary>
        public long ShopRuleID { get; set; }

        /// <summary>
        /// 商户券模板编号【仅商户赠与商场的券模板此列有值】
        /// </summary>
        public string ShopRuleNo { get; set; }
        #endregion

        #region 券使用范围设置
        /// <summary>
        /// 是否开启使用范围（true：开启，false：不开启）
        /// </summary>
        public bool IsUseDist { get; set; }

        /// <summary>
        /// 使用范围距离（单位：千米）
        /// </summary>
        public double DistKM { get; set; }
        #endregion

        /// <summary>
        /// 券激活状态
        /// </summary>
        public ActiveStatus ActiveStatus { get; set; }

        /// <summary>
        /// 是否开启券过期提醒（true：开启，false：不开启）
        /// </summary>
        public bool IsExpireMsg { get; set; }

        /// <summary>
        /// 跳转按钮配置
        /// </summary>
        public JumpButton JumpButton { get; set; }

        /// 券过期提醒时间设置（当开启了过期提醒时此设置有效）
        /// </summary>
        public MsgTime ExpireMsgTime { get; set; }

        /// <summary>
        /// 是否参与结算
        /// </summary>
        public bool? InSettlement { get; set; }

        /// <summary>
        /// 抖音券ID
        /// </summary>
        public string DyCouponID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CardVoucherRule()
        {
            GraphicDescList = new List<GraphicDesc>();
            BusineServiceList = new List<long>();
            EntranceList = new List<Entrance>();
            PartTimeList = new List<int>();
            JoinShopList = new List<JoinShop>();
            JoinMallList = new List<JoinMall>();
            DPTList = new List<DailyPartTime>();

        }
    }

    #endregion

    #region 图文介绍

    /// <summary>
    /// 图文介绍
    /// </summary>
    public class GraphicDesc
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string ImgUrl { get; set; }

        /// <summary>
        /// 介绍
        /// </summary>
        public string Desc { get; set; }
    }

    #endregion

    #region 自定义入口

    /// <summary>
    /// 自定义入口
    /// </summary>
    public class Entrance
    {
        /// <summary>
        /// 入口名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 引导语
        /// </summary>
        public string Guide { get; set; }

        /// <summary>
        /// 网页链接
        /// </summary>
        public string Url { get; set; }
    }

    #endregion

    #region 核销商场

    /// <summary>
    /// 核销商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinMall
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商场Logo
        /// </summary>
        public string Logo { get; set; }
    }

    #endregion

    #region 核销商家

    /// <summary>
    /// 核销商家
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
        /// <summary>
        /// 商场ID（商家对应的商场ID）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 补差比例（例：75%在此处值为 75.0）
        /// </summary>
        public double CompenScale { get; set; }
    }

    #endregion

    #region 每日可用时段

    /// <summary>
    /// 每日可用时段
    /// </summary>
    public class DailyPartTime
    {
        /// <summary>
        /// 星期(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public int Week { get; set; }

        /// <summary>
        /// 适用时段[开始]
        /// </summary>
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束]
        /// </summary>
        public TimeSpan TimeEnd { get; set; }
    }

    #endregion

    #region 跳转按钮
    /// <summary>
    /// 跳转按钮
    /// </summary>
    public class JumpButton
    {
        /// <summary>
        /// 显示按钮（true：显示，false：不显示）
        /// </summary>
        public bool Show { get; set; }

        /// <summary>
        /// 按钮名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 系统资源ID
        /// </summary>
        public long SysResID { get; set; }
    }
    #endregion

    #region 消息提醒时间配置
    /// <summary>
    /// 消息提醒时间配置
    /// </summary>
    public class MsgTime
    {
        /// <summary>
        /// 提前时间
        /// </summary>
        public int Ahead { get; set; }

        /// <summary>
        /// 具体通知时间（时分秒）
        /// </summary>
        public TimeSpan NoticeTime { get; set; }
    }
    #endregion
}
