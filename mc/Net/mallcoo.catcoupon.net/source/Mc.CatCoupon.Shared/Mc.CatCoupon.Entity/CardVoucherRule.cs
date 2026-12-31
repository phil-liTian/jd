using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    #region 卡券规则信息实体

    /// <summary>
    /// 卡券规则信息实体,   改成接口：实体不在猫管家这边
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherRule /*: IAutoIncr<long>*/
    {
        /*
        #region 常量

        /// <summary>
        /// 卡券规则ID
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
        */
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券规则编号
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
        /*
        /// <summary>
        /// 图文介绍
        /// </summary>
        public List<GraphicDesc> GraphicDescList { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 商务服务集合
        /// </summary>
        public List<long> BusineServiceList { get; set; }

        /// <summary>
        /// 入口集合
        /// </summary>
        public List<Entrance> EntranceList { get; set; }
        */
        #region 券有效期

        /// <summary>
        /// 有效期是否为空[true:没有有效期;false:有有效期]
        /// </summary>
        public bool IsEmptyValidityDate { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        public bool IsFixedDate { get; set; }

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

        /// <summary>
        /// 是否为全部时段可用【废弃】
        /// </summary>
        [Obsolete]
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
        public bool IsShareLQLink { get; set; }

        /// <summary>
        /// 用户领券后是否可以转赠其他好友
        /// </summary>
        public bool IsDonationUser { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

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
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场Logo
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
        [Obsolete]
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束](选择了抵扣停车时长才有这个选项)【废弃】
        /// </summary>
        [Obsolete]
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
        /*
        /// <summary>
        /// 微信审核状态
        /// </summary>
        public CheckState WXCheckState { get; set; }

        /// <summary>
        /// 微信减少库存失败数量
        /// </summary>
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
        public string WXCardID { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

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
        /// 默认构造函数
        /// </summary>
        public CardVoucherRule()
        {
            GraphicDescList = new List<GraphicDesc>();
            BusineServiceList = new List<long>();
            EntranceList = new List<Entrance>();
            PartTimeList = new List<int>();
            JoinShopList = new List<JoinShop>();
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

    #region 核销商家

    /// <summary>
    /// 核销商家
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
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
        public TimeSpan TimeEnd { get; set; }*/
    }

    #endregion
}
