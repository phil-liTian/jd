namespace Mallcoo.LiteApp.Business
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
        /// Token地址
        /// </summary>
        public string? MiniAccessToken { get; set; }
        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public string? Service_Config { get; set; }

        /// <summary>
        /// 订单总金额的限额
        /// </summary>
        public string? OrderPriceLimit { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Service_OpenService { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? MessageServiceDomain { get; set; }

        

        /// <summary>
        /// 
        /// </summary>
        public string? Service_LiteApp2Service { get; set; }
        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public string? MiniAppMainPath { get; set; }

        /// <summary>
        /// 需要加载的仓储
        /// </summary>
        public string[]? Dependency { get; set; }

        /// <summary>
        ///MongoDB_MP_OPService的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_MP_OPService { get; set; }

        /// <summary>
        /// MongoDB_MP_SP_Mall的mongodb配置
        /// </summary>
        public MongoDBSetting? MongoDB_MP_SP_Mall { get; set; }

        public MongoDBSetting? MongoDB_MP_LiteApp { get; set; }


        /// <summary>
        /// Tracing配置
        /// </summary>
        public TracingSetting? Tracing { get; set; }




        /// <summary>
        /// MallClient地址
        /// </summary>
        public string? Server_MallClient { get; set; }


        /// <summary>
        /// 用户中心Service
        /// </summary>
        public string? Server_UserClient { get; set; }
        /// <summary>
        /// 小程序Service
        /// </summary>
        public string? Server_LiteAppClient { get; set; }


        /// <summary>
        /// Server_OPClient
        /// </summary>
        public string? Server_OPClient { get; set; }
        /// <summary>
        /// Server_CommonClient
        /// </summary>
        public string? Server_CommonClient { get; set; }


        /// <summary>
        /// 开放平台服务地址
        /// </summary>
        public string? Server_OpenPlatform { get; set; }
        /// <summary>
        /// res
        /// </summary>
        public string? SiteDomain_Res { get; set; }


        /// <summary>
        /// SiteDomain_HomeApi
        /// </summary>
        public string? SiteDomain_HomeApi { get; set; }
        /// <summary>
        /// 付费会员
        /// </summary>
        public string? Service_Member { get; set; }


        /// <summary>
        /// SiteDomain_Home
        /// </summary>
        public string? SiteDomain_Home { get; set; }

        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? AliISVMiniAppId { get; set; }




        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? HomePageUrl { get; set; }


        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? DomainUrl { get; set; }


        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? Domain_ResUrl { get; set; }


        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? domain_dynamicImagePath { get; set; }


        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? DownloadExportSiteUrl { get; set; }


        /// <summary>
        /// 阿里服务商小程序AppId
        /// </summary>
        public string? AliTemplateMiniAppId { get; set; }

        #region
        /// <summary>
        /// redis地址
        /// </summary>
        public string Redis_LiteApp { get; set; }
        /// <summary>
        /// redis库
        /// </summary>
        public string Redis_LiteApp_DB { get; set; }
        #endregion

        #region isv公钥私钥
        /// <summary>
        /// 私钥dotnot
        /// </summary>
        public string merchantPrivateKey { get; set; }
        /// <summary>
        /// 公钥
        /// </summary>
        public string alipayPublicKey { get; set; }
        #endregion

        /// <summary>
        /// 优惠api接口地址
        /// </summary>
        public string HuiApiUrl { get; set;}
        /// <summary>
        /// 团购API接口地址
        /// </summary>
        public string TuanApiUrl { get; set; }


        public string Server_UserRiskControl { get; set; }

        public string UploadBasePath { get; set; }

        public string AES_Key { get; set; }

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
