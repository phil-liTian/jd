using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 获取指定券明细接口回参DTO
    /// </summary>
    public class CouponDetailModel
    {
        #region 券信息
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID（券中心的模板ID）
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 撤销核销次数
        /// </summary>
        public long CancelCount { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool? IsThirdVCode { get; set; }

        /// <summary>
        /// 平台类型（领取平台）
        /// </summary>
        public CouponChangePlatformV2 OPType { get; set; }

        /// <summary>
        /// 渠道ID【渠道分类】
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 渠道编号
        /// </summary>
        public string ChannelNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        #region 用户相关信息

        /// <summary>
        /// 原始UID
        /// </summary>
        public long OriginalUID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        #endregion

        #region 核销相关信息

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

        /// <summary>
        /// 核销来源描述
        /// </summary>
        public string VerificationSourceDesc { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商场ID
        /// </summary>
        public long OperatorMallID { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        #endregion

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 批次编号
        /// </summary>
        public string BatchNO { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称【一级渠道名称】
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// POS机ID【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人名称【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 场次信息【场次券专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

        #region 发券方信息（只有主动发券有，用户手动领取的没有此信息）
        /// <summary>
        /// 发券商户ID（没有为0）
        /// </summary>
        public long SendShopID { get; set; }

        /// <summary>
        /// 发券方（没有为none）
        /// </summary>
        public OperationMethod SendType { get; set; }
        #endregion

        /// <summary>
        /// 券平台类别（1：猫酷券）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 核销方版本ID
        /// </summary>
        public long VerifiRuleVersionID { get; set; }

        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【集团券有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别【冗余券模板】
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        #region 补差相关配置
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
        #endregion

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠（true：支持，false：不支持）
        /// </summary>
        public bool IsDonation { get; set; }
        #endregion

        /// <summary>
        /// 商户ID（商户券有值）
        /// </summary>
        public long ShopID { get; set; }
        #endregion

        #region 券模板信息
        /// <summary>
        /// 券中心的卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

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

        /// <summary>
        /// 可用时段描述
        /// </summary>
        public string PartTimeDesc { get; set; }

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

        #region 集团券相关信息
        /// <summary>
        /// 集团券模板编号【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public string GroupRuleNo { get; set; }
        #endregion

        #region 转赠配置
        /// <summary>
        /// 可转赠次数
        /// </summary>
        public int DonationCount { get; set; }
        #endregion

        #endregion

        #region 其它信息
        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName;

        /// <summary>
        /// 适用商场集合
        /// </summary>
        public List<JoinMall> JoinMallList;

        /// <summary>
        /// 适用商户集合
        /// </summary>
        public List<JoinShop> JoinShopList;
        #endregion
    }
}
