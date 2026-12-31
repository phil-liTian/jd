namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询商场商户支付渠道配置结果集
    /// </summary>
    public class QueryMallShopPayChannelConfigResult : ResponseModelOld<MallShopPayChannelConfigModel>
    {

    }

    /// <summary>
    /// 商场商户支付渠道配置实体
    /// </summary>
    public class MallShopPayChannelConfigModel
    {
        /// <summary>
        /// 电商收付通配置
        /// </summary>
        public WxPayNewConfigModel WxPayNewConfig { get; set; }
        /// <summary>
        /// 微信商圈收付通配置
        /// </summary>
        public WxbCirclePayConfigModel WxbCirclePayConfig { get; set; }
        /// <summary>
        /// 聚合支付配置
        /// </summary>
        public JdAggregateConfigModel JdAggregateConfig { get; set; }

        /// <summary>
        /// 通联支付
        /// </summary>
        public AllInPayConfigModel AllInPayConfig { get; set; }
    }
    /// <summary>
    /// 电商收付通配置
    /// </summary>
    public class WxPayNewConfigModel
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 平台业务列表
        /// </summary>
        public List<PlatformAppInfo> PlatformAppList { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }
        /// <summary>
        /// 是否启用资金出境
        /// </summary>
        public bool FundOverseaEnabled { get; set; }
        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }
        /// <summary>
        /// 支持的商户ID列表
        /// </summary>
        public List<long> ShopIds { get; set; }
        /// <summary>
        /// 支持的进件主体Id列表
        /// </summary>
        public List<int> OrgIds { get; set; }
        /// <summary>
        /// 进件主体信息列表
        /// </summary>
        public List<CommonDicInfo> OrgInfoList { get; set; }
    }
    /// <summary>
    /// 商圈收付通配置
    /// </summary>
    public class WxbCirclePayConfigModel
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }
        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long PaymentMchId { get; set; }
        /// <summary>
        /// 手续费收款商户Id
        /// </summary>
        public long ChargeMchId { get; set; }
        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double ChargeRate { get; set; }
        /// <summary>
        ///电商平台承担手续费
        /// </summary>
        public bool PlatformBearFee { get; set; }

        /// <summary>
        /// 统一收款账号
        /// </summary>
        public List<ShopPaymentAccountInfo> PaymentAccounts { get; set; }

        /// <summary>
        /// 统一手续费收款账号
        /// </summary>
        public List<ShopPaymentAccountInfo> ChargeAccounts { get; set; }

        /// <summary>
        /// 平台业务列表
        /// </summary>
        public List<PlatformAppInfo> PlatformAppList { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }

        /// <summary>
        /// 是否启用手续费开票
        /// </summary>
        public bool InvoiceEnabled { get; set; }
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
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }

        /// <summary>
        /// 支持的进件主体Id列表
        /// </summary>
        public List<int> OrgIds { get; set; }
        /// <summary>
        /// 进件主体信息列表
        /// </summary>
        public List<CommonDicInfo> OrgInfoList { get; set; }
    }
    /// <summary>
    /// 聚合支付配置
    /// </summary>
    public class JdAggregateConfigModel
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 平台业务列表
        /// </summary>
        public List<PlatformAppInfo> PlatformAppList { get; set; }


        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }
    }


    /// <summary>
    /// 商户收款账号
    /// </summary>
    public class ShopPaymentAccountInfo
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }
    }

    /// <summary>
    /// 平台业务类型
    /// </summary>
    public class PlatformAppInfo
    {
        /// <summary>
        /// 应用Id
        /// </summary>
        public int AppId { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string AppName { get; set; }

    }

    /// <summary>
    /// 通用字典信息
    /// </summary>
    public class CommonDicInfo
    {
        /// <summary>
        /// 应用Id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        ///是否支持
        /// </summary>
        public bool IsSupport { get; set; }
    }

    /// <summary>
    /// 通联支付配置
    /// </summary>
    public class AllInPayConfigModel {
        // <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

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

        /// <summary>
        /// 通联 orgid
        /// </summary>
        public string ThirdOrgId { get; set; }

        /// <summary>
        /// 支持的应用ID列表
        /// </summary>
        public List<int> AppIds { get; set; }

        /// <summary>
        /// 平台业务列表
        /// </summary>
        public List<PlatformAppInfo> PlatformAppList { get; set; }


        /// <summary>
        /// 选择支付账号列表
        /// </summary>
        public List<PayAccountInfo> PayAccountList { get; set; }

        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double ChargeRate { get; set; }

    }

    public class PayAccountInfo { 
    
        /// <summary>
        /// 账号ID
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 账号名称
        /// </summary>
        public string Name { get; set; }
    }

}