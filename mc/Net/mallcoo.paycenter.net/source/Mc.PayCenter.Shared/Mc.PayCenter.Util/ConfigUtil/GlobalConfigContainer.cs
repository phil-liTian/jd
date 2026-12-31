namespace Mc.PayCenter.Util
{

    /// <summary>
    /// 配置
    /// </summary>
    public class GlobalConfigContainer
    {

        /// <summary>
        /// redis地址
        /// </summary>
        public string? Redis_PayCenter { get; set; }
        /// <summary>
        /// redis库
        /// </summary>
        public string? Redis_PayCenter_DB { get; set; }



        /// <summary>
        /// tracing地址
        /// </summary>
        public string? RabbitMQ_TraceLogs { get; set; }
        /// <summary>
        /// 导出路径
        /// </summary>
        public bool? writeDebugLogToMQ { get; set; }

        /// <summary>
        /// 用户中心Service
        /// </summary>
        public string? UserService { get; set; }

        /// <summary>
        /// 手动退款单的mp后台访问链接
        /// </summary>
        public string? ManualRefundOrderUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? AliNotifyUrl { get; set; }
        /// <summary>
        /// Oss站点地址
        /// </summary>
        public string? AliAppNotifyUrl { get; set; }
        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public string? AliNotifyUrlV1 { get; set; }
        /// <summary>
        /// 云账户通知地址
        /// </summary>
        public string? AliAppNotifyUrlV1 { get; set; }

        /// <summary>
        /// 配置中心
        /// </summary>
        public string? AliJsNotifyUrl { get; set; }

        /// <summary>
        /// 支付宝小程序回调地址
        /// </summary>
        public string? AliMinNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxMpNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WftWxNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxAppNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxNoSecNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxMinNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UnionPayNotifyUrl { get; set; }


        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UnionRefundNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? PaPayResultUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? PaPayNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? PaPayCancelUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UmsNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UmsQueryUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UmsPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UmsMinPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UmsMinNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdPayNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdPayResultUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdPayRefundNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbSignNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbPubKeyGetUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbUserPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbOrderQueryUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbRefundUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbRefundQueryUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbUserSignUrl { get; set; }




        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbNoSecRefundNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbNoSecUserSignUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbNoSecSignNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbDoBusinessUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbNoSecPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? ReturnUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UnionBackUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UnionQueryUrl { get; set; }


        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? UnionPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? PaPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? PaBackUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? MediaUploadUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? ApplymentsOrderUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? ModifySettleMentUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? QuerySettleMentUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxPayNewPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? WxPayNewReturnNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? DepositAmount { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? LowDepositAmount { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? LowDepositAmountMallId { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdNoSecPayDomainUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdNoSecPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdNoPayRefundNotifyUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CCBMinPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? AllInPayDomainUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? AllInPayNoticeUrl { get; set; }

        /// <summary>
        /// 分账开关
        /// </summary>
        public bool? AllInPayTransferSwitch { get; set; }

        /// <summary>
        /// 分账限制金额
        /// </summary>
        public string? AllInPayTransferAmount { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbQRPayUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? CmbQRPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdAggregateDomainUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdAggregateAgentNum { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdAggregateAccessKey { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JdAggregateSecretKey { get; set; }

        /// <summary>
        /// 白条分期相关
        /// </summary>
        public string? ClientDomain { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? JavaPayDomain { get; set; }

        /// <summary>
        /// 银联商务全民付移动支付站点地址
        /// </summary>
        public string? QmfDomainUrl { get; set; }

        /// <summary>
        /// 银联商务全民付移动支付通知地址
        /// </summary>
        public string? QmfPayNoticeUrl { get; set; }




        /// <summary>
        /// 微信商圈收付通
        /// </summary>
        public string? WxBusinessCirclePayNoticeUrl { get; set; }

        /// <summary>
        /// 微信支付分免密支付
        /// </summary>
        public string? WxPointNoSecNotifyUrl { get; set; }

        /// <summary>
        /// 江苏银行一码付站点地址
        /// </summary>
        public string? JsbDomainUrl { get; set; }

        /// <summary>
        /// 江苏银行一码付通知地址
        /// </summary>
        public string? JsbPayNoticeUrl { get; set; }

        /// <summary>
        /// 卓悦汇站点地址
        /// </summary>
        public string? InJoyPayDomainUrl { get; set; }

        /// <summary>
        /// 卓悦汇通知地址
        /// </summary>
        public string? InJoyWxminPayNoticeUrl { get; set; }

        /// <summary>
        /// 支付回调地址
        /// </summary>
        public string? OpService { get; set; }

        /// <summary>
        /// 支付宝小程序服务商appid
        /// </summary>
        public string? AliMinISVAppId { get; set; }

        /// <summary>
        /// 支付宝小程序服务商支付宝公钥
        /// </summary>
        public string? AliMinISVPublicKey { get; set; }

        /// <summary>
        /// 支付宝小程序服务商应用私钥
        /// </summary>
        public string? AliMinISVPrivateKey { get; set; }

        /// <summary>
        /// 云闪付站点地址
        /// </summary>
        public string? YunShanFuDomainUrl { get; set; }

        /// <summary>
        /// 云闪付通知地址
        /// </summary>
        public string? YsfMinPayNoticeUrl { get; set; }

        /// <summary>
        /// 银联商务全民付微信公众号支付站点地址
        /// </summary>
        public string? QmfWxDomainUrl { get; set; }

        /// <summary>
        /// 银联商务全民付微信公众号支付通知地址
        /// </summary>
        public string? QmfWxPayNoticeUrl { get; set; }

        /// <summary>
        /// 商户服务地址
        /// </summary>
        public string? MallService { get; set; }

        /// <summary>
        /// 通用支付通知地址
        /// </summary>
        public string? CommonPayNoticeUrl { get; set; }
        /// <summary>
        /// 电商商场appid
        /// </summary>
        public string? WxPayNewMallAppId { get; set; }
        /// <summary>
        /// 发票中心
        /// </summary>
        public string? InvoiceCenterService { get; set; }
        /// <summary>
        /// 发票中心 
        /// </summary>
        public string? SiteDomain_MP { get; set; }





        #region Job配置

        /// <summary>
        /// 获取支付平台证书文件
        /// </summary>
        public string? WxGetPlatFormCertUrl { get; set; }

        /// <summary>
        /// 商圈收付通查询进件状态地址
        /// </summary>
        public string? ApplyMentStateQueryUrl { get; set; }

        /// <summary>
        /// 京东聚合支付账单存放地址
        /// </summary>
        public string? BillExportPath { get; set; }
        /// <summary>
        /// 招行二维码支付V2退款地址
        /// </summary>
        public string? CmbRefundUrlV2 { get; set; }
        /// <summary>
        /// 招行二维码支付V2退款查询地址
        /// </summary>
        public string? CmbRefundQueryUrlV2 { get; set; }



        /// <summary>
        /// 京东聚合增开签约签署跳转链接
        /// </summary>
        public string? JdaMerchantSignBackUrl { get; set; }

        /// <summary>
        /// 京东支付退款地址
        /// </summary>
        public string? JdRefundUrl { get; set; }

        /// <summary>
        /// 京东支付查询地址
        /// </summary>
        public string? JdQueryUrl { get; set; }
        /// <summary>
        /// 京东支付退款查询地址
        /// </summary>
        public string? JdRefundQueryUrl { get; set; }
        /// <summary>
        /// Ums退款地址
        /// </summary>
        public string? UmsRefundUrl { get; set; }


        /// <summary>
        /// Ums退款查询地址
        /// </summary>
        public string? UmsRefundQueryUrl { get; set; }
        /// <summary>
        /// 微信商圈收付通退款通知地址
        /// </summary>
        public string? WxBusinessCirclePayReturnNoticeUrl { get; set; }
        /// <summary>
        /// 云闪付小程序支付退款通知地址
        /// </summary>
        public string? YsfMinPayRefundNoticeUrl { get; set; }
        /// <summary>
        /// 通用支付退款通知地址
        /// </summary>
        public string? CommonPayRefundNoticeUrl { get; set; }


        /// <summary>
        /// BillEmailServerHost
        /// </summary>
        public string? BillEmailServerHost { get; set; }

        /// <summary>
        /// BillMailAddressPwd
        /// </summary>
        public string? BillMailAddressPwd { get; set; }

        /// <summary>
        /// BillMailAddress
        /// </summary>
        public string? BillMailAddress { get; set; }


        /// <summary>
        /// EmailSenderId
        /// </summary>
        public string? EmailSenderId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? FlushOrderLog { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? UserCenter_RabbitMQ { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Park_RabbitMQ { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? RabbitMQ_PayCenter { get; set; }


        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public string? MaxExportCount { get; set; }

        /// <summary>
        /// 导出数据存放目录
        /// </summary>
        public string? ExportPath { get; set; }

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public string? SingleQueryCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? DownloadExportSiteUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? ExportTemp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? ExportDownLoad { get; set; }

        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public string? Site_Upload { get; set; }

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public string? CmbSignNotifyUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? EmailServiceDomain { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? SettlementServiceDomain { get; set; }

        /// <summary>
        /// 告警中心地址
        /// </summary>
        public string AlarmService { get; set; }

        /// <summary>
        /// 告警ID
        /// </summary>
        public string AlarmID { get; set; }


        #endregion


        #region   实际没使用的


        /// <summary>
        /// 通知间隔 
        /// </summary>
        public string? NotifyInterval { get; set; }
        /// <summary>
        /// 最大通知次数 
        /// </summary>
        public string? Max_NotifyCount { get; set; }
        #endregion


        #region m端使用配置

        /// <summary>
        /// 公共静态资源库 
        /// </summary>
        public string? SiteDomain_Res { get; set; }


        /// <summary>
        /// SiteDomain_UserCenter 
        /// </summary>
        public string? SiteDomain_UserCenter { get; set; }
        /// <summary>
        /// 支付API地址
        /// </summary>
        public string? SiteDomain_API { get; set; }
        /// <summary>
        /// SiteDomain_Home 
        /// </summary>
        public string? SiteDomain_Home { get; set; }

        /// <summary>
        /// 支付API地址 
        /// </summary>
        public string? PayCenterAPI { get; set; }
        /// <summary>
        /// Service_OPService 
        /// </summary>
        public string? Service_OPService { get; set; }


        /// <summary>
        /// UserConnectServer 
        /// </summary>
        public string? UserConnectServer { get; set; }
        /// <summary>
        /// UserCenter 
        /// </summary>
        public string? UserCenter { get; set; }

        /// <summary>
        /// WebSiteKey 
        /// </summary>
        public string? WebSiteKey { get; set; }
        /// <summary>
        /// 图片虚拟目录地址 
        /// </summary>
        public string? Site_i1 { get; set; }


        #endregion

        /// <summary>
        /// 需要加载的仓储
        /// </summary>
        public string[]? Dependency { get; set; }

        /// <summary>
        /// MongoDB_PayCenter的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_PayCenter { get; set; }

        /// <summary>
        /// MongoDB_SP_Mall的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_SP_Mall { get; set; }


        /// <summary>
        /// 支付中心mysql配置
        /// </summary>
        public string? PayCenterMySqlDB { get; set; }

        /// <summary>
        /// 支付中心doris配置
        /// </summary>
        public string? PayCenterDorisDB { get; set; }

        /// <summary>
        /// Tracing配置
        /// </summary>
        public TracingSetting? Tracing { get; set; }


    }

    /// <summary>
    /// Transfer的mongodb配置
    /// </summary>
    public class MongoDBSetting
    {
        public string? ConnString { get; set; }


        public string? DbName { get; set; }
    }


    public class TracingSetting
    {
        public string? ConnString { get; set; }
        /// <summary>
        /// 系统Id
        /// </summary>
        public string? SystemID { get; set; }
        /// <summary>
        /// 系统名称
        /// </summary>
        public string? SystemName { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        public string? Environment { get; set; }
    }
}
