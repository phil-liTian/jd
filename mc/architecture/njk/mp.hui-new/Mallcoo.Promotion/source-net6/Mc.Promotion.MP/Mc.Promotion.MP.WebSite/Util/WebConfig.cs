using Mc.Promotion.BaseRepository;

namespace Mc.Promotion.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "mc-hui-mp";
        public static readonly string SystemName = "活动优惠MP";
        public static Dictionary<string, string> IndexDataDic
        {
            get
            {
                if (EnvironmentType == "1" || EnvironmentType == "2")
                {
                    return new Dictionary<string, string>() {
                    { "wxCount", "0F255D45447449DA85A2E33B827908F7" }, { "wxGroup", "9E2EC38B05F5430A819AA8640AF6C134" }, { "bonusCount", "0AD3B2687F724152A92CA8F4EC4217DD" } , { "bonusGroup", "0D2D257B20D641BE9DEBBCD4F23CC1F0" },
                    { "couponCount", "ED7452FB5D504BF8A2FA293B32DFA730" }, { "couponGroup", "1AD716F56E084B6F963B4CAAF778569C" }, { "memberCount", "11C4C91A22D44B7D890FBF458AC2803E" } , { "memberGroup", "E9888722F5344EEA97D15429EDB9AB6E" },
                    { "parkMoneyCount", "62A4E10DB8ED49608AEF4F36B662E86A" }, { "parkMoneyGroup", "C764868368CB4E32B542CC6FA2DFAAA7" }, { "tuanOrderCount", "C848441ACCFC452C97D6CFE174769436" } , { "tuanPayOrderGroup", "814D541E1C0647139A1A4F7704FCABCC" },
                    { "userGrowthGroup", "83FCE22C034A42E495C5BA1E27F72094" }, { "memberGrowthGroup", "7855F29FD87D4C60AD692C7C6388FAF1" }, { "sendCouponGroup", "FACA8CFD99BD499995E4D3FD3425CEC3" } , { "destructionCouponGroup", "FA361C884F63426FBD062FFCA497384D" },
                    { "parkPayGroup", "D415C680B3084DD6A64F615ECA9B6C2F" }, { "tuanOrderGroup", "51339712631D4E65A6CF15E5C95E8D9F" }, { "activityGroup", "A50FB4A6418C41B6B95960B641AE5F8A" } , { "promotionGroup", "DF52A9C7EB7946AD82983F20487DAE24" }
                    };
                }
                else
                {
                    return new Dictionary<string, string>() {
                    { "wxCount", "9D41E974DD4D4B868BF9811FBE50798E" }, { "wxGroup", "BB63CC0B31B44EC380019917520460DE" }, { "bonusCount", "E638F17354A045FEBAF4B38A208CB1AC" } , { "bonusGroup", "2930F378B3EA4ADC841FB4F6C145301F" },
                    { "couponCount", "E668BD25BDB94951AAA81C3953AEC989" }, { "couponGroup", "FF1D03DCFE554B028DAF048A4DF38F46" }, { "memberCount", "E9BA901878EC437BADDBE1CB94BF4875" } , { "memberGroup", "A7FB3A84491A42FD86579D3D8EE501DE" },
                    { "parkMoneyCount", "5521F2444D1E49498DC99C438A6843B2" }, { "parkMoneyGroup", "DBFF14B781DC45A7B866F33E74F543CF" }, { "tuanOrderCount", "6D997E480F6D45C0A06B498E23B2D304" } , { "tuanPayOrderGroup", "13B3A74D588547C388670512D24EAC86" },
                    { "userGrowthGroup", "C4095FE681584BE0B3B0EEA3F400ACC7" }, { "memberGrowthGroup", "6E285E2E628D4BFF9FF89676A7CCA01D" }, { "sendCouponGroup", "9B3F5A33E4574EBDA19B97B883D3BE5E" } , { "destructionCouponGroup", "210B1AFFD2B64DEE9F0606B8C575C53E" },
                    { "parkPayGroup", "65F58E05033D4265BE61FE8EB0CAFD8F" }, { "tuanOrderGroup", "DB890FAE2B264D1F9792A21D19EEC30F" }, { "activityGroup", "A6B3ABA314004827B74F52B790E66618" } , { "promotionGroup", "347B6BF2B22440BC9436F37A8BA2FE2D" }
                    };
                }

            }
        }
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }
        /// <summary>
        /// 测试-t，预览发布-p，正式空字符串
        /// </summary>
        public static string EnvironmentDomainFlag
        {
            get
            {
                var flag = "-t";
                if (EnvironmentType == "1")
                {
                    flag = "-p";
                }
                else if (EnvironmentType == "2")
                {
                    flag = "";
                }

                return flag;
            }
        }
        /// <summary>
        /// AuthDomain
        /// </summary>
        public static string AuthDomain
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AuthDomain"];
            }
        }

        public static int AppID = 4;//项目版商场层
        #region 支付宝商圈授权地址
        /// <summary>
        /// 支付宝商圈授权地址
        /// </summary>
        public static readonly string AlipayAppAuthorizationUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(AlipayAppAuthorizationUrl)];
        /// <summary>
        /// 支付宝商圈授权地址（isv新主体猫酷）
        /// </summary>
        public static readonly string AlipayAppAuthorizationUrl2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(AlipayAppAuthorizationUrl2)];
        /// <summary>
        /// 支付宝小程序授权地址
        /// </summary>
        public static readonly string AlipayMiniAuthorizationUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(AlipayMiniAuthorizationUrl)];
        #endregion
        #region 淘宝开放平台Isv的appkey
        public static string TaobaoIsvAppID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TaobaoIsvAppID)];
        public static string TaobaoIsvAppID_Sand = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TaobaoIsvAppID_Sand)];
        private static string _IsTaobaoSand = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(IsTaobaoSand)];
        /// <summary>
        /// 淘宝开放平台环境是否使用沙箱
        /// </summary>
        public static bool IsTaobaoSand
        {
            get
            {
                return _IsTaobaoSand == "1";
            }
        }

        #endregion

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string DynamicImgFolder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 加载的地址(接口地址，随时变更)
        /// </summary>
        public static string loadUrl = string.Empty;

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];
        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;
        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc2"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"] ;
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 资源站点
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 后台主域名
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// pmsn站点
        /// </summary>
        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 轻应用站点
        /// </summary>
        public static string SiteDomain_SPLapp = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_SPLapp"];

        /// <summary>
        /// 轻应用站点-活动优惠
        /// </summary>
        public static string SiteDomain_SPLappHui = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_SPLappHui"];
        /// <summary>
        /// 轻应用站点-我的
        /// </summary>
        public static readonly string SiteDomain_UserCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_UserCenter"];
        /// <summary>
        /// 满赠
        /// </summary>
        public static readonly string SiteDomain_Incentive = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Incentive"];

        /// <summary>
        /// 轻应用站点-停车场
        /// </summary>
        public static readonly string SiteDomain_Park = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Park"];
        /// <summary>
        /// 轻应用站点-团购
        /// </summary>
        public static string SiteDomain_SPLappTuan = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_SPLappTuan"];
        /// <summary>
        /// 轻应用站点-电影
        /// </summary>
        public static string SiteDomain_SPLappMovie = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_SPLappMovie"];
        /// <summary>
        /// 轻应用站点-标准版抽奖
        /// </summary>
        public static string SiteDomain_SPLuckDraw = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_SPLappLuckDraw"];
        /// <summary>
        /// 轻应用站点-内容管理
        /// </summary>
        public static string SiteDomain_LappContent = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_LappContent"];
        /// <summary>
        /// 开放平台
        /// </summary>
        public static string SiteDomain_OpenPlatform = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_OpenPlatform"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_TaobaoProxyService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_TaobaoProxyService)];

        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];

        /// <summary>
        /// 卡券服务2.0
        /// </summary>
        public static string SiteDomain_CardVoucherService_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherService_v2"];

        /// <summary>
        /// 会员站点
        /// </summary>
        public static string User_Mp_Domain = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["User_Mp_Domain"];

        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];

        /// <summary>
        /// 集团券
        /// </summary>
        public static string SiteDomain_Ext_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Ext_Coupon"];

        /// <summary>
        /// 项目版CMS站点地址
        /// </summary>
        public static string SiteDomain_CMS_XMB = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CMS_XMB"].Trim();

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// Api
        /// </summary>
        public static string Mallcoo_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["mallcoo_api"];

        /// <summary>
        /// 游戏
        /// </summary>
        public static string Lottery = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Lottery"];

        /// <summary>
        /// 游戏后台
        /// </summary>
        public static string SiteDomain_Lottery = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Lottery"];

        /// <summary>
        /// 抽奖service
        /// </summary>
        public static string SiteDomain_LotteryService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_LotteryService"];
        /// <summary>
        /// 新版抽奖
        /// </summary>
        public static string SiteDomain_FunService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_FunService"];
        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Tuan"];

        /// <summary>
        /// 消息中心
        /// </summary>
        public static string Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_MessageCenter"];

        /// <summary>
        /// 消息中心V2
        /// </summary>
        public static string Service_MessageCenter2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_MessageCenter2"];

        /// <summary>
        /// mallservice
        /// </summary>
        public static string SiteDomain_MallService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MallService"];

        /// <summary>
        /// 内容管理API
        /// </summary>
        public static string SiteDomain_ContentAPI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ContentAPI"];
        /// <summary>
        /// 内容管理MP
        /// </summary>
        public static string SiteDomain_ContentMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ContentMP"];

        /// <summary>
        /// 服务市场
        /// </summary>
        public static string SiteDomain_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ServiceMarket"];

        /// <summary>
        /// 服务市场API
        /// </summary>
        public static string Service_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_ServiceMarket"];

        /// <summary>
        /// 付费会员Service
        /// </summary>
        public static string Service_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_VIP"];
        /// <summary>
        /// 付费会员MP
        /// </summary>
        public static string MP_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MP_VIP"];

        /// <summary>
        /// meituanService
        /// </summary>
        public static string SiteDomain_MeiTuanService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MeiTuanService"];

        /// <summary>
        /// 美味点菜链接
        /// </summary>
        public static string MWEE_OrderDishes = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MWEE_OrderDishes"];
        /// <summary>
        /// 餐饮前端
        /// </summary>
        public static string SiteDomain_Catering = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Catering"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string Site_Upload = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string Site_Oss = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["OssUrl"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string SiteDomain_OSS = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_OSS"];

        /// <summary>
        /// OSS文件上传目录
        /// </summary>
        public static string UploadFile_OSS = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadFile_OSS"];

        /// <summary>
        /// OSS文件下载URL
        /// </summary>
        public static string DownloadUrl_OSS = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DownloadUrl_OSS"];
        /// <summary>
        /// 集团券 接口
        /// </summary>
        public static string Couponthird_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Couponthird_Service"];

        /// <summary>
        /// 定制站点
        /// </summary>
        public static string SiteDomain_CustomService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CustomService"];

        /// <summary>
        /// 餐饮客户端
        /// </summary>
        public static string SiteDomain_Catering_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Catering_API"];

        /// <summary>
        /// 小程序
        /// </summary>
        public static string Liteapp_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Liteapp_Service"];

        /// <summary>
        /// 支付中心
        /// </summary>
        public static string Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_Pay"];

        /// <summary>
        /// 礼品兑换api
        /// </summary>
        public static string Gift_Api = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Gift_Api)];

        /// <summary>
        /// 电商Service
        /// </summary>
        public static string ShoppingMall_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ShoppingMall_Service"];

        /// <summary>
        /// 品牌管理Service
        /// </summary>
        public static string Brand_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Brand_Service"];
        /// <summary>
        /// 资源站点
        /// </summary>
        public static string Domain_Port_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Domain_Port_Url"];


        #region 页面管理v1
        /*  public static Business.PageBuild.ViewModel.PageJsonSettings PageJsonSettings
          {
              get
              {
                  return new Business.PageBuild.ViewModel.PageJsonSettings()
                  {
                      UcSiteDomain = SiteDomain_UserCenter.Replace("http:", "https:"),//
                      ImgKoubei = SiteDomain_UserCenter + "assets/images/koubei.png",
                      ImgLoading = string.Format("http://res{0}.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif", WebConfig.EnvironmentDomainFlag),
                      ImageDomain = DynamicImagePath,
                      NoImageSrc = DefaultSrcFullAddr
                  };
              }
          }*/
        #endregion

        #region 页面管理v2
        /*public static Business.PageBuildV2.ViewModel.PageJsonSettings PageJsonSettingsV2
        {
            get
            {
                return new Business.PageBuildV2.ViewModel.PageJsonSettings()
                {
                    UcSiteDomain = SiteDomain_UserCenter.Replace("http:", "https:"),//
                    ImgKoubei = SiteDomain_UserCenter + "assets/images/koubei.png",
                    ImgLoading = string.Format("http://res{0}.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif", WebConfig.EnvironmentDomainFlag),
                    ImageDomain = DynamicImagePath,
                    NoImageSrc = DefaultSrcFullAddr
                };
            }
        }*/
        #endregion

        #region 新美大
        /// <summary>
        /// 新美大（美团）isv AppKey
        /// </summary>
        public static readonly string MeituanIsvAppKey = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(MeituanIsvAppKey)];
        #endregion

        /// <summary>
        /// 通知消息队列连接字符串
        /// </summary>
        public static string RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RabbitMq_Connection_String"];

        /// <summary>
        /// 电商接口
        /// </summary>
        public static string Shopping_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Shopping_Service"];
        /// <summary>
        /// 查询时间
        /// </summary>
        public static string Search_Minute = "5";

        /// <summary>
        /// 用户前端API
        /// </summary>
        public static string Site_API_Home = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_API_Home"];

        /// <summary>
        /// 小程序公用页面地址
        /// </summary>
        public static string Site_AppletsUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_AppletsUrl"];

        /// <summary>
        /// 二维码一次请求次数
        /// </summary>
        public static int WxQrRequestCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["WxQrRequestCount"]);

        /// <summary>
        /// tracingkafka链接地址
        /// </summary>
        public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 二维码链接中间页地址
        /// </summary>
        public static string PQRTransferUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PQRTransferUrl"];

        /// <summary>
        /// 二维码链接中间页地址
        /// </summary>
        public static string SiteDomain_BIService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_BIService"];


        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Site_Commpage = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Commpage"];
        /// <summary>
        /// 优惠核心Service
        /// </summary>
        public static string ParkDiscount_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscount_Service"];
        /// <summary>
        /// 优惠核心场景ID
        /// </summary>
        public static string Commpage_SceneID = "101";//SceneType.Preferential
        /// <summary>
        /// 优惠核心业务类型[优惠]
        /// </summary>
        public static string Commpage_BusiType = "4";//BusiType.BusiType.Discount 
        /// <summary>
        /// 优惠核心业务类型[活动]
        /// </summary>
        public static string Commpage_BusiType_Activity = "5";//BusiType.BusiType.Activity 

        /// <summary>
        /// 产品销控服务地址
        /// </summary>
        internal static string PMS_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PMS_Service"];
        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Park_Discount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Park_Discount"];

        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
