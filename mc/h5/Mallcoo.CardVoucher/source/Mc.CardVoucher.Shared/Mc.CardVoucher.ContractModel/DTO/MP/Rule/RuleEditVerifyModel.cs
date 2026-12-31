using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Rule
{
    /// <summary>
    /// 券模板 新增/编辑 信息确认Model
    /// </summary>
    public class RuleEditVerifyModel
    {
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
        /// 卡券类型描述
        /// </summary>
        public string TypeDesc { get; set; }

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
        /// 券有效期描述
        /// </summary>
        public string IndateDesc { get; set; }

        /// <summary>
        /// 库存总数描述
        /// </summary>
        public string StoreCountDesc { get; set; }

        /// <summary>
        /// 核销方描述
        /// </summary>
        public string VerificationDesc { get; set; }

        /// <summary>
        /// 是否开启口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 是否开启口令验证描述
        /// </summary>
        public string IsPwdForVerifyDesc { get; set; }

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
        /// 是否第三方券描述
        /// </summary>
        public string IsThirdVCodeDesc { get; set; }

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
        /// 停车券优惠说明描述
        /// </summary>
        public string InsteadDesc { get; set; }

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
        /// 券码展示类型描述
        /// </summary>
        public string ShowTypeDesc { get; set; }

        /// <summary>
        /// 可用星期描述
        /// </summary>
        public string WeekDesc { get; set; }

        /// <summary>
        /// 可用时段描述集合（注：原始数据中会根据星期重复记录）
        /// </summary>
        public HashSet<string> DPTDescList { get; set; }

        /// <summary>
        /// 券适用业务描述
        /// </summary>
        public string ApplyChannelDesc { get; set; }

        /// <summary>
        /// 券适用商场描述
        /// </summary>
        public string JoinMallDesc { get; set; }

        /// <summary>
        /// 券优惠金额补差描述
        /// </summary>
        public string IsCompensationDesc { get; set; }

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠描述
        /// </summary>
        public string IsDonationDesc { get; set; }

        /// <summary>
        /// 可转赠次数描述
        /// </summary>
        public string DonationCountDesc { get; set; }
        #endregion

        #region 补贴比例配置

        /// <summary>
        /// 补贴比例配置说明
        /// </summary>
        public string CompenScaleDesc { get; set; }
        #endregion

        /// <summary>
        /// 券激活状态
        /// </summary>
        public ActiveStatus ActiveStatus { get; set; }

        #region 券使用范围设置
        /// <summary>
        /// 券使用范围设置说明
        /// </summary>
        public string UseDistDesc { get; set; }
        #endregion

        /// <summary>
        /// 消息提醒设置说明
        /// </summary>
        public string MsgDesc { get; set; }

        /// <summary>
        /// 跳转按钮说明
        /// </summary>
        public string JumpButtonDesc { get; set; }

        /// <summary>
        /// 是否参与结算
        /// </summary>
        public bool? InSettlement { get; set; }

        /// <summary>
        /// 是否参与结算说明
        /// </summary>
        public string InSettlementDesc { get; set; }

        /// <summary>
        /// 抖音券ID
        /// </summary>
        public string DyCouponID { get; set; }
    }
}
