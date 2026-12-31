using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 获取券模板详情 接口回参DTO
    /// </summary>
    public class GetRuleDetailModel
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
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
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        #region 券有效期

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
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
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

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

        #endregion

        #region 创建及修改基本信息
        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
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
        /// 微信card_id
        /// </summary>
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

        /// <summary>
        /// 商户ID【商家券有值】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否已做过投放
        /// </summary>
        public bool IsPutIn { get; set; }

        /// <summary>
        /// 券激活状态
        /// </summary>
        public ActiveStatus ActiveStatus { get; set; }

        /// <summary>
        /// 券模板可以修改（true：可以，false：不行）
        /// </summary>
        public bool RuleCanEdit { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string Opinion { get; set; }
    }
}
