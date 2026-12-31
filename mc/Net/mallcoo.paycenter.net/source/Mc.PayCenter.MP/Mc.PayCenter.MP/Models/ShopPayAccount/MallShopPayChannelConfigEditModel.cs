using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商场商户支付渠道配置编辑实体
    /// </summary>
    public class shopMallPayChannelConfigEditModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 是否启用电商收付通
        /// </summary>
        public bool WxPayNewEnabled { get; set; }
        /// <summary>
        /// 电商收付通保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> WxPayNewAppIds { get; set; }
        /// <summary>
        /// 支持的进件主体类型列表
        /// </summary>
        public List<int> WxPayNewOrgIds { get; set; }

        /// <summary>
        /// 支持的商户ID列表
        /// </summary>
        public List<long> WxPayNewShopIds { get; set; }
        /// <summary>
        /// 是否启用资金出境
        /// </summary>
        public bool FundOverseaEnabled { get; set; }
        /// <summary>
        /// 微信电商收付通退款期限（天）
        /// </summary>
        public int WxPayNewRefundPeriod { get; set; }


        /// <summary>
        /// 是否启用商圈收付通
        /// </summary>
        public bool WxbCircleEnabled { get; set; }
        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long CricleMchId { get; set; }
        /// <summary>
        /// 手续费收款商户Id
        /// </summary>
        public long CricleChargeMchId { get; set; }
        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double CricleChargeRate { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> WxbCircleAppIds { get; set; }
        /// <summary>
        /// 选中得进件主体类型
        /// </summary>
        public List<int> WxbCircleOrgIds { get; set; }

        /// <summary>
        /// 是否启用聚合支付
        /// </summary>
        public bool JdAggregateEnabled { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> JdaAppIds { get; set; }

        /// <summary>
        /// 是否启用手续费开票
        /// </summary>
        public bool InvoiceEnabled { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public string InvoiceGoodsCode { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string InvoiceGoodsName { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public double InvoiceRate { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string InvoiceSpecs { get; set; }
        /// <summary>
        /// 规格
        /// </summary>
        public string InvoiceUnit { get; set; }

        /// <summary>
        /// 分类编码
        /// </summary>
        public string InvoiceClassificationCode { get; set; }

        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }


        #region 通联支付


        /// <summary>
        /// 启用通联支付
        /// </summary>
        public bool AllInPayEnabled { get; set; }


        /// <summary>
        /// 关联支付账号配置id
        /// </summary>
        public string AllInPayAccountConfigId { get; set; }

        /// <summary>
        /// 商场通联结算户
        /// 该账户为商场在通联侧开设的用于在微信、支付宝等支付平台商户号中关联的提现银行卡号。且该通联商户号必须是通联“储值卡专用户”类型。
        /// </summary>
        public string MallAllInSettlementAccountNo { get; set; }

        /// <summary>
        /// 补差账户
        /// 商场在通联侧用于支出补差部分资金的账户
        /// </summary>
        public string AllInPaySubsidyAccountNo { get; set; }

        /// <summary>
        /// 交易完成后退款期限（天）
        /// </summary>
        public int AllInPayRefundPeriod { get; set; }

        /**
         * 业务要求客部分资金解冻分账后，因必须该资金被支付平台（微信支付宝等）提现到结算户后的第二关才能被清分，
         * 例如微信侧配置每周一次提现，则此处支付分账与抽佣分账建议至少设置8天，那么会在第8关的早8点统一对前一关解冻的资金进行清分。
         * 所以需要基于支付平台的提现逻辑进行设置。不建议小于2天。
         * 补差资金因为都是单独充值的，可以设置一个相对较短的时间，但需要确补差资金冲入后的第二天才能进行补差分账。
         */

        /// <summary>
        /// 最短支付分账期限（天）
        /// </summary>
        public int AllInPayShortestSharingPeriod { get; set; }

        /// <summary>
        /// 最短抽佣分账期限（天）
        /// </summary>
        public int AllInPayShortestCommissionPeriod { get; set; }

        /// <summary>
        /// 最短补差分账期限（天）
        /// </summary>
        public int AllInPayShortestSubsidyPeriod { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AllInPayAppIds { get; set; }

        /// <summary>
        /// 通联侧的机构号
        /// </summary>
        public string ThirdOrgId { get; set; }


        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double ChargeRate { get; set; }
        #endregion
    }
}