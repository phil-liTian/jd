using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取当前用户的指定一张卡券详细信息 出参
    /// </summary>
    public class GetCVIDetailByIDAndUserModel
    {
        #region 券模板表数据

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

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

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 用户是否可以分享领券链接
        /// </summary>
        public bool IsShareLQLink { get; set; }

        /// <summary>
        /// 用户领券后是否可以转赠其他好友
        /// </summary>
        public bool IsDonationUser { get; set; }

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
        /// 是否需要校验使用者手机
        /// </summary>
        public bool IsVerifyPhone { get; set; }

        /// <summary>
        /// 场次信息【场次券专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

        #endregion

        #region 券表数据

        /// <summary>
        /// 卡券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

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
        /// 券码生成 条码 或 二维码 展示的地址
        /// </summary>
        public string VCodeUrl { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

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
        /// 投放券模板ID【不得传输到客户端存储】
        /// </summary>
        public long PICMID { get; set; }
        
        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 有效期开始时间描述【老，兼容小程序老版写法】
        /// </summary>
        public string ValidityPeriodStartDesc { get; set; }

        /// <summary>
        /// 有效期截止时间描述【老，兼容小程序老版写法】
        /// </summary>
        public string ValidityPeriodEndDesc { get; set; }

        /// <summary>
        /// 有效期开始时间描述【新】
        /// </summary>
        public string ValidityPeriodStartDescNew { get; set; }

        /// <summary>
        /// 有效期截止时间描述【新】
        /// </summary>
        public string ValidityPeriodEndDescNew { get; set; }

        /// <summary>
        /// 有效期完整描述（未使用）
        /// </summary>
        public string ValidityPeriodDesc { get; set; }

        /// <summary>
        /// 过期时间描述
        /// </summary>
        public string OverdueTimeDesc { get; set; }

        /// <summary>
        /// 核销时间描述
        /// </summary>
        public string OperatorTimeDesc { get; set; }

        /// <summary>
        /// 可用时段描述
        /// </summary>
        public string PartTimeDesc { get; set; }

        #endregion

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
        /// 券Logo集合
        /// </summary>
        public List<string> LogoList { get; set; }

        /// <summary>
        /// 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
        /// </summary>
        public bool IsPartTimeUse { get; set; }
    }
}
