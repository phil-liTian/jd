using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 商户商场支付渠道配置(进件商户相关)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopMallPayChannelConfig : IEntity<string>
    {
        /// <summary>
        /// MallId
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }
        /// <summary>
        /// 进件大类
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        ///扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument Extend { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
    }
    /// <summary>
    /// 微信商圈收付通基础扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxbCirclePayBaseExt
    {
        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 收款方商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 手续费收款商户Id
        /// </summary>
        public long ChargeMchId { get; set; }
        /// <summary>
        /// 手续费收款商户号
        /// </summary>
        public string ChargeMchNo { get; set; }
        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double ChargeRate { get; set; }
        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }
        /// <summary>
        /// 是否启用手续费开票
        /// </summary>
        public bool InvoiceEnabled { get; set; }
        /// <summary>
        /// 发票参数配置
        /// </summary>
        public WxbcInvoiceConfig InvoiceConfig { get; set; }
        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }

        /// <summary>
        /// 支持的进件主体Id列表
        /// </summary>
        public List<int> OrgIds { get; set; }
    }


    /// <summary>
    /// 商圈发票配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxbcInvoiceConfig
    {
        /// <summary>
        /// 商品编码
        /// </summary>
        public string GoodsCode { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public double Rate { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string Specs { get; set; }
        /// <summary>
        /// 规格
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 分类编码
        /// </summary>
        public string ClassificationCode { get; set; }
    }




    /// <summary>
    /// 微信电商收付通基础扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxPayNewBaseExt
    {
        /// <summary>
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }
        /// <summary>
        /// 是否启用资金出境
        /// </summary>
        public bool FundOverSeaEnabled { get; set; }

        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }
        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<long> ShopIds { get; set; }
        /// <summary>
        /// 支持的进件主体Id列表
        /// </summary>
        public List<int> OrgIds { get; set; }

    }

    /// <summary>
    /// 京东聚合支付基础扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdAggregatePayBaseExt
    {
        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }

    }

    /// <summary>
    /// 通联支付基础扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AllInBaseExt
    {
        /// <summary>
        /// 关联支付账号配置id
        /// </summary>
        public string PayAccountConfigId { get; set; }

        /// <summary>
        /// 商场通联结算户
        /// 该账户为商场在通联侧开设的用于在微信、支付宝等支付平台商户号中关联的提现银行卡号。且该通联商户号必须是通联“储值卡专用户”类型。
        /// </summary>
        public string MallAllInSettlementAccountNo { get; set; }

        /// <summary>
        /// 补差账户
        /// 商场在通联侧用于支出补差部分资金的账户
        /// </summary>
        public string SubsidyAccountNo { get; set; }

        /// <summary>
        /// 交易完成后退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }

        #region 各类分账期限
        /**
         * 业务要求客部分资金解冻分账后，因必须该资金被支付平台（微信支付宝等）提现到结算户后的第二关才能被清分，
         * 例如微信侧配置每周一次提现，则此处支付分账与抽佣分账建议至少设置8天，那么会在第8关的早8点统一对前一关解冻的资金进行清分。
         * 所以需要基于支付平台的提现逻辑进行设置。不建议小于2天。
         * 补差资金因为都是单独充值的，可以设置一个相对较短的时间，但需要确补差资金冲入后的第二天才能进行补差分账。
         */

        /// <summary>
        /// 最短支付分账期限（天）
        /// </summary>
        public int ShortestSharingPeriod { get; set; }

        /// <summary>
        /// 最短抽佣分账期限（天）
        /// </summary>
        public int ShortestCommissionPeriod { get; set; }

        /// <summary>
        /// 最短补差分账期限（天）
        /// </summary>
        public int ShortestSubsidyPeriod { get; set; }

        #endregion

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }

        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double ChargeRate { get; set; }

        /// <summary>
        /// 通联 orgid
        /// </summary>
        public string ThirdOrgId { get; set; }
    }
}
