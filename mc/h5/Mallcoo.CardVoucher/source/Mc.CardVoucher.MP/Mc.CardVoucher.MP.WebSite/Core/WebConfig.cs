using System.Web;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.MP.WebSite.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "Coupon_MPAPI";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "卡券系统后台接口";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        #endregion

        /// <summary>
        /// Kafka消息队列配置信息
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        /// <summary>
        /// 加载的地址(接口地址，随时变更)
        /// </summary>
        public static string loadUrl = string.Empty;

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain = ConfigurationManager.AppSettings[nameof(SiteDomain)];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];

        /// <summary>
        /// 单点登录地址
        /// </summary>
        public static string Site_Passport = ConfigurationManager.AppSettings[nameof(Site_Passport)];

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];

        /// <summary>
        /// OpService
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];


        /// <summary>
        /// Service_eyes基本路径
        /// </summary>
        public static string Service_eyes = ConfigurationManager.AppSettings[nameof(Service_eyes)];

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

        /// <summary>
        /// JS基础路径（仅域名，不带后面url）
        /// </summary>        
        public static string Site_JSBasePath2 = ConfigurationManager.AppSettings[nameof(Site_JSBasePath2)];

        /// <summary>
        /// 文件上传基础路径 - 内网
        /// </summary>        
        public static string Site_Upload = ConfigurationManager.AppSettings["Site_Upload"];

        /// <summary>
        /// 文件上传基础路径 - 外网（页面）
        /// </summary>        
        public static string Site_Upload_Web = ConfigurationManager.AppSettings["Site_Upload_Web"];

        /// <summary>
        /// 上传文件目录的Key
        /// </summary>
        public static string UploadBaseKey => ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = ConfigurationManager.AppSettings[nameof(Site_Config)];

        /// <summary>
        /// 标准版API
        /// </summary>
        public static string API_Home10 = ConfigurationManager.AppSettings[nameof(API_Home10)];

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// Home C端站点
        /// </summary>
        public static string Site_MP_Home = ConfigurationManager.AppSettings[nameof(Site_MP_Home)];

        /// <summary>
        /// res资源
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings[nameof(SiteDomain_Res)];

        /// <summary>
        /// res资源
        /// </summary>
        public static string SiteDomain_MpRes = ConfigurationManager.AppSettings[nameof(SiteDomain_MpRes)];

        /// <summary>
        /// 后台站点url地址
        /// </summary>
        public static string Site_MP = ConfigurationManager.AppSettings[nameof(Site_MP)];

        #region 新增的其他的站点的url



        /// <summary>
        /// 抽奖站点url地址
        /// </summary>
        public static string Site_MP_Lottery = ConfigurationManager.AppSettings[nameof(Site_MP_Lottery)];

        /// <summary>
        /// 团购站点url地址
        /// </summary>
        public static string Site_MP_Tuan = ConfigurationManager.AppSettings[nameof(Site_MP_Tuan)];

        /// <summary>
        /// 签到站点url地址
        /// </summary>
        public static string Site_MP_User = ConfigurationManager.AppSettings[nameof(Site_MP_User)];

        /// <summary>
        /// 积分换礼站点url地址
        /// </summary>
        public static string Site_MP_Gift = ConfigurationManager.AppSettings[nameof(Site_MP_Gift)];

        /// <summary>
        /// 问卷调查站点url地址
        /// </summary>
        public static string Site_MP_Content = ConfigurationManager.AppSettings[nameof(Site_MP_Content)];

        /// <summary>
        /// 满赠站点url地址
        /// </summary>
        public static string Site_MP_Incentive = ConfigurationManager.AppSettings[nameof(Site_MP_Incentive)];

        /// <summary>
        /// 卡券C端站点
        /// </summary>
        public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)];

        /// <summary>
        /// 礼品卡站点
        /// </summary>
        public static string Site_GiftCard = ConfigurationManager.AppSettings[nameof(Site_GiftCard)];

        /// <summary>
        /// 商场券后台站点
        /// </summary>
        public static string Site_MP_MallcooCoupon = ConfigurationManager.AppSettings[nameof(Site_MP_MallcooCoupon)];

        /// <summary>
        /// 微信券后台站点
        /// </summary>
        public static string Site_MP_WXCoupon = ConfigurationManager.AppSettings[nameof(Site_MP_WXCoupon)];

        /// <summary>
        /// 微信券新增页面
        /// </summary>
        public static string Site_WeixinCouponAdd = ConfigurationManager.AppSettings[nameof(Site_WeixinCouponAdd)];

        /// <summary>
        /// 武商券后台站点
        /// </summary>
        public static string Site_MP_CouponWuShang = ConfigurationManager.AppSettings[nameof(Site_MP_CouponWuShang)];

        /// <summary>
        /// 昂捷券后台站点
        /// </summary>
        public static string Site_MP_CouponEnjoyit = ConfigurationManager.AppSettings[nameof(Site_MP_CouponEnjoyit)];

        /// <summary>
        /// 科传券后台站点
        /// </summary>
        public static string Site_MP_CouponKeChuan = ConfigurationManager.AppSettings[nameof(Site_MP_CouponKeChuan)];

        /// <summary>
        /// 云闪付券后台站点
        /// </summary>
        public static string Site_MP_CouponYunShanFu = ConfigurationManager.AppSettings[nameof(Site_MP_CouponYunShanFu)];

        /// <summary>
        /// 券码导出后台站点
        /// </summary>
        public static string Site_MP_CouponCodeExport = ConfigurationManager.AppSettings[nameof(Site_MP_CouponCodeExport)];

        /// <summary>
        /// 猫管家MP站点地址
        /// </summary>
        public static string Site_MP_CatCoupon = ConfigurationManager.AppSettings[nameof(Site_MP_CatCoupon)];

        /// <summary>
        /// 电商MP站点地址
        /// </summary>
        public static string Site_MP_Shopping = ConfigurationManager.AppSettings[nameof(Site_MP_Shopping)];

        /// <summary>
        /// 券码导出service
        /// </summary>
        public static string Service_CouponCodeExport = ConfigurationManager.AppSettings[nameof(Service_CouponCodeExport)];

        /// <summary>
        /// MallService
        /// </summary>
        public static string Service_Mall => ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// 小程序管理MP站点地址
        /// </summary>
        public static string Site_MP_Liteapp = ConfigurationManager.AppSettings[nameof(Site_MP_Liteapp)];

        #endregion

        #region 获取API接口数据

        /// <summary>
        /// 抽奖前端(获取API接口数据)
        /// </summary>
        public static string Site_Lottery = ConfigurationManager.AppSettings[nameof(Site_Lottery)];

        /// <summary>
        /// 卡券客户端
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        #endregion

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 导出时间间隔
        /// </summary>
        public static string Search_Minute = ConfigurationManager.AppSettings["Search_Minute"];

        /// <summary>
        /// 支持上传的excel文件格式
        /// </summary>
        public static string Excel_Support_Type = ConfigurationManager.AppSettings[nameof(Excel_Support_Type)];

        /// <summary>
        /// 从 es 中单次读取的最大数据量
        /// </summary>
        public static int ES_OneGetMax = int.Parse(ConfigurationManager.AppSettings[nameof(ES_OneGetMax)]);

        /// <summary>
        /// 券明细导出的定时导出数量（表示超出该数量的导出任务会定时到凌晨去执行）
        /// </summary>
        public static int ES_CardVoucherInfo_TimingCount => int.Parse(ConfigurationManager.AppSettings[nameof(ES_CardVoucherInfo_TimingCount)]);

        /// <summary>
        /// 深业appID
        /// </summary>
        public static string ShenYe_AppID => ConfigurationManager.AppSettings[nameof(ShenYe_AppID)];


        #region 返回首页

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static RedirectResult GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }

            return new RedirectResult(string.Format("/home/error?msg={0}", HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)));
        }

        #endregion

        #region 跨域处理

        #region 支持跨域
        /// <summary>
        /// 支持跨域
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        public static void CrossDomain(HttpRequestBase request, HttpResponseBase response)
        {
            XmlNodeList NodeList = GetCrossDomainHosts();

            for (int i = 0; i < NodeList.Count; i++)
            {
                if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
                {
                    //response.Headers.Add("Access-Control-Allow-Origin", request.Headers["Origin"]);
                    string originUrl = string.Format("{0}://{1}", request.UrlReferrer.Scheme, request.UrlReferrer.Host);
                    response.Headers.Add("Access-Control-Allow-Origin", originUrl);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    break;
                }
            }
        }
        #endregion

        #region 获取需要跨域的HOST集合

        /// <summary>
        /// 获取需要跨域的HOST集合
        /// </summary>
        private static XmlNodeList GetCrossDomainHosts()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Host.xml")); //加载xml  
            return xmlDoc.SelectNodes("Hosts/Host"); //xml节点的路径
        }

        #endregion

        #endregion

        /// <summary>
        /// 集团券模板支持变更适用商场的最大发券数量（超出此发券数量后将不能变更）
        /// </summary>
        public static int Max_GroupRule_Edit_JoinMall_SendCoupon_Count => int.Parse(ConfigurationManager.AppSettings[nameof(Max_GroupRule_Edit_JoinMall_SendCoupon_Count)]);

        /// <summary>
        /// mp登录错误页
        /// </summary>
        public static string SiteDomain_MPErrorPage => ConfigurationManager.AppSettings[nameof(SiteDomain_MPErrorPage)];
    }
}