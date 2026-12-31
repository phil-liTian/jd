using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券附属模板表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponAffiliate : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 券ID（券中心CardVoucherInfo.ID）
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券ID（券模块的券ID）
        /// </summary>
        public long PlatformCouponID { get; set; }

        /// <summary>
        /// 券模块的卡券模板ID
        /// </summary>
        public long PlatformRuleID { get; set; }

        /// <summary>
        /// 券模块的卡券模板编号
        /// </summary>
        public string PlatformRuleNo { get; set; }

        /// <summary>
        /// 券中心的卡券模板ID
        /// </summary>
        public long CouponCenterRuleID { get; set; }

        /// <summary>
        /// 券中心的卡券模板编号
        /// </summary>
        public string CouponCenterRuleNo { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 券Icon图
        /// </summary>
        public string Icon { get; set; }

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


        #region 券有效期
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
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 用户是否可以分享领券链接
        /// </summary>
        public bool IsShareLQLink { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        ///// <summary>
        ///// 参与商家集合（核销商户）
        ///// </summary>
        //public List<JoinShop> JoinShopList { get; set; }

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

        #endregion

        /// <summary>
        /// 兑换说明
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string YouHuiInfo { get; set; }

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
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        #region 集团券相关信息
        /// <summary>
        /// 集团券模板ID【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 集团券模板编号【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public string GroupRuleNo { get; set; }
        #endregion

        #region 商户相关信息
        /// <summary>
        /// 商户券模板ID【仅商户赠与商场的券模板此列有值】
        /// </summary>
        public long ShopRuleID { get; set; }

        /// <summary>
        /// 商户券模板编号【仅商户赠与商场的券模板此列有值】
        /// </summary>
        public string ShopRuleNo { get; set; }
        #endregion

        #region 备用字段

        /// <summary>
        /// 备用字段1
        /// </summary>
        public RemarkNode Remark1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public RemarkNode Remark2 { get; set; }

        /// <summary>
        /// 备用字段3
        /// </summary>
        public RemarkNode Remark3 { get; set; }

        /// <summary>
        /// 备用字段4
        /// </summary>
        public RemarkNode Remark4 { get; set; }

        /// <summary>
        /// 备用字段5
        /// </summary>
        public RemarkNode Remark5 { get; set; }

        /// <summary>
        /// 备用字段6
        /// </summary>
        public RemarkNode Remark6 { get; set; }

        /// <summary>
        /// 备用字段7
        /// </summary>
        public RemarkNode Remark7 { get; set; }

        /// <summary>
        /// 备用字段8
        /// </summary>
        public RemarkNode Remark8 { get; set; }

        /// <summary>
        /// 备用字段9
        /// </summary>
        public RemarkNode Remark9 { get; set; }

        /// <summary>
        /// 备用字段10
        /// </summary>
        public RemarkNode Remark10 { get; set; }

        #endregion

        #region 转赠配置
        /// <summary>
        /// 可转赠次数
        /// </summary>
        public int DonationCount { get; set; }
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
        /// 跳转按钮配置
        /// </summary>
        public JumpButton JumpButton { get; set; }

        /// <summary>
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


        #region 创建及修改基本信息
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
        /// 构造函数
        /// </summary>
        public CouponAffiliate()
        {
            this.State = State.Normal;
            this.CreateTime = this.UpdateTime = DateTime.Now;
        }

    }

    #region 备用字段
    /// <summary>
    /// 备用字段
    /// </summary>
    public class RemarkNode
    {
        /// <summary>
        /// 原始字段名
        /// </summary>
        public string OriginalName { get; set; }

        /// <summary>
        /// 原始字段值
        /// </summary>
        public string OriginalValue { get; set; }

        /// <summary>
        /// 描述字段名
        /// </summary>
        public string DescName { get; set; }

        /// <summary>
        /// 描述字段值
        /// </summary>
        public string DescValue { get; set; }
    }
    #endregion

}
