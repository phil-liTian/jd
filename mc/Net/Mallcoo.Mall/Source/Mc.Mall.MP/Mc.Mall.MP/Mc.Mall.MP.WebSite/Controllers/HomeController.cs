using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Index;
using Mc.MPUserIdentity.Enum;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace Mc.Mall.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        //static Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MPAuth);
        static HomeController()
        {
            //client.OnRequest += (request) =>
            //{
            //    var cookie = "";
            //    foreach (var k in System.Web.HttpContext.Current.Request.Cookies.AllKeys)
            //    {
            //        cookie += string.Format("{0}={1};", k, System.Web.HttpContext.Current.Request.Cookies[k].Value);
            //    }
            //    request.Content.Headers.Add("Cookie", cookie);
            //};
            //client.OnResponse += Client_OnResponse;

        }

        //private static void Client_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        //{
        //    ;
        //}

        private NewsRepo newsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<NewsRepo>();
            }
        }

        /// <summary>
        /// 模板
        /// </summary>
        private static TemplateRepo templateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TemplateRepo>();
            }
        }

        private static MallSiteRepo mallSiteRepo => RepositoryContainer.Resolve<MallSiteRepo>();

        public async Task<ActionResult> IndexV1(long? mallID)
        {
            if (mallID.HasValue)
            {
                return RedirectToAction("Index", "Mall", new { mallID = mallID.Value });
            }
            var list = await newsRepo.GetList("", 1, false, Mc.Mall.Enum.Status.Normal, 1, 5);

            string url = "";
            string url12 = "";
            string url14 = "";
            switch (Identity.CMSUser.IdentityType)
            {
                case MPUserIdentity.Enum.CMSUserType.InnerUser:
                    url = "//mp{0}.mallcoo.cn/Mall/List/";
                    //url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=10003&groupID=1";
                    url12 = "//crm.mp{0}.mallcoo.cn";
                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=10003";
                    break;
                case MPUserIdentity.Enum.CMSUserType.MallUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "//mp{0}.mallcoo.cn/Mall/Index?mallID=" + mid;
                            url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                            //url12 = "//crm.mp{0}.mallcoo.cn/?mallID=10296";
                            url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/?mallID" + mid;
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.ShopUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        var sid = Identity.CMSUser.ShopIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "";
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/?shopID=" + sid;
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.GroupMallUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        if (Identity.CMSUser.MallIDList.Where(x => x >= 10000).ToList().Count > 0)
                        {
                            url = "//mp{0}.mallcoo.cn/Mall/List/";
                            var mid = Identity.CMSUser.MallIDList.Where(x => x >= 10000).FirstOrDefault();
                            if (mid > 0)
                            {
                                //url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                url12 = "//crm.mp{0}.mallcoo.cn";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                            }
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.GroupShopUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "";
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.OperatingUser:
                case MPUserIdentity.Enum.CMSUserType.MallGroupUser:
                    //MallIDList如果有标准版商场，则跳转//mp{0}.mallcoo.cn/Mall/List/，否则//cms.mp{0}.mallcoo.cn/
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        if (Identity.CMSUser.MallIDList.Where(x => x >= 10000).ToList().Count > 0)
                        {
                            url = "//mp{0}.mallcoo.cn/Mall/List/";
                            var mid = Identity.CMSUser.MallIDList.Where(x => x >= 10000).FirstOrDefault();
                            if (mid > 0)
                            {
                                //url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                url12 = "//crm.mp{0}.mallcoo.cn";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                            }
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                default:
                    break;
            }

            //string url1 = (Identity.CMSUser.IdentityType== MPUserIdentity.Enum.CMSUserType.InnerUser || (Identity.CMSUser.MallIDList!=null && Identity.CMSUser.MallIDList.Count>0 && Identity.CMSUser.MallIDList.FirstOrDefault()>= 10000)) ? "//mp{0}.mallcoo.cn/Mall/List/" : "//cms.mp{0}.mallcoo.cn/";//运营中心
            string url2 = "//portal.mp{0}.mallcoo.cn/";//wifi管理
            string url3 = "//onebox.mp{0}.mallcoo.cn/";//数据通设备管理
            string url4 = "//sw.mp{0}.mallcoo.cn/";//探针设备管理
            string url5 = "";//蓝牙设备管理
            //string url6 = "//eyes.mp{0}.mallcoo.cn/";//猫眼商场运营分析
            string url6 = "//me.mp{0}.mallcoo.cn/";//猫眼商场运营分析
            string url7 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/list/";//消费者画像
            string url8 = "//shop.mp{0}.mallcoo.cn/";//店铺分析
            string url10 = "//huodong.mp{0}.mallcoo.cn/";//活动平台
            string url11 = "//mp{0}.mallcoo.cn/a/customtools/";//接口监控
            string url13 = "//plugin.mp{0}.mallcoo.cn/";//服务市场
            


            string c = "";
            switch (WebConfig.EnvironmentType)
            {
                case "0":
                    c = "-t";
                    break;
                case "1":
                    c = "-p";
                    break;
                case "2":
                    c = "";
                    break;
                default:
                    c = "-t";
                    break;
            }
            ViewBag.Url1 = string.Format(url, c);
            ViewBag.Url2 = string.Format(url2, c);
            ViewBag.Url3 = string.Format(url3, c);
            ViewBag.Url4 = string.Format(url4, c);
            ViewBag.Url5 = string.Format(url5, c);
            ViewBag.Url6 = string.Format(url6, c);
            ViewBag.Url7 = string.Format(url7, c);
            ViewBag.Url8 = string.Format(url8, c);
            ViewBag.Url10 = string.Format(url10, c);
            ViewBag.Url11 = string.Format(url11, c);
            ViewBag.Url12 = string.Format(url12, c);
            ViewBag.Url13 = string.Format(url13, c);
            ViewBag.Url14 = string.Format(url14, c);
            

            try
            {
                //判断是审计用户Url1跳转到日志中心
                if (Mc.Mall.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Mall.MP.WebSite.Util.PermissionList.NoneBusiness, 38) && !Identity.CMSUser.RoleIDList.Contains(1))
                {
                    long defaultMallId = 10008;
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Any())
                    {
                        defaultMallId = Identity.CMSUser.MallIDList.FirstOrDefault();
                    }
                    string urlBzlog = "http://bzlog.mp{0}.mallcoo.cn/BzLog/List?mallID=" + defaultMallId;
                    ViewBag.Url1 = string.Format(urlBzlog, c);
                }
            }
            catch
            {
                //出错不影响主逻辑
            }


            ViewBag.NewsList = list;
            ViewBag.UserName = string.IsNullOrEmpty(Identity.CMSUser.NickName) ? Identity.CMSUser.Name : Identity.CMSUser.NickName;

            return View();
        }

        public async Task<ActionResult> Index(long? mallID)
        {
            if (mallID.HasValue)
            {
                return RedirectToAction("Index", "Mall", new { mallID = mallID.Value });
            }
            var list = await newsRepo.GetList("", 1, false, Mc.Mall.Enum.Status.Normal, 1, 5);

            string url = "";
            string url6 = "";
            string url12 = "";
            string url14 = "";
            string url17 = "";
            string url_dongchaditu = "//mp{0}.mallcoo.cn/a/custom/laike";
            bool isShowDongCha = false;
            switch (Identity.CMSUser.IdentityType)
            {
                case MPUserIdentity.Enum.CMSUserType.InnerUser:
                    url = "//mp{0}.mallcoo.cn/Mall/List/";
                    url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                    url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=10003";
                    url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=10008";
                    isShowDongCha = true;
                    break;
                case MPUserIdentity.Enum.CMSUserType.MallUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "//mp{0}.mallcoo.cn/Mall/Index?mallID=" + mid;
                            url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me/" + mid;
                            url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                            url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/?mallID" + mid;
                        }
                        url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                        isShowDongCha = true;
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.ShopUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        var sid = Identity.CMSUser.ShopIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "";
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/?shopID=" + sid;
                        }
                        url17 = "//shopping.mp-t.mallcoo.cn/Order/Index?shopID=" + sid;
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.GroupMallUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        if (Identity.CMSUser.MallIDList.Where(x => x >= 10000).ToList().Count > 0)
                        {
                            url = "//mp{0}.mallcoo.cn/Mall/List/";
                            var mid = Identity.CMSUser.MallIDList.Where(x => x >= 10000).FirstOrDefault();
                            if (mid > 0)
                            {
                                //url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                //url12 = "//crm.mp{0}.mallcoo.cn";
                                url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                            }
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.GroupShopUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        var mid = Identity.CMSUser.MallIDList.FirstOrDefault();
                        if (mid >= 10000)
                        {
                            url = "";
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.OperatingUser:
                    //MallIDList如果有标准版商场，则跳转//mp{0}.mallcoo.cn/Mall/List/，否则//cms.mp{0}.mallcoo.cn/
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        if (Identity.CMSUser.MallIDList.Where(x => x >= 10000).ToList().Count > 0)
                        {
                            isShowDongCha = true;
                            url = "//mp{0}.mallcoo.cn/Mall/List/";
                            var mid = Identity.CMSUser.MallIDList.Where(x => x >= 10000).FirstOrDefault();
                            if (mid > 0)
                            {
                                //url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                //url12 = "//crm.mp{0}.mallcoo.cn";
                                url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                            }
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }

                    }
                    break;
                case MPUserIdentity.Enum.CMSUserType.MallGroupUser:
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        if (Identity.CMSUser.MallIDList.Where(x => x >= 10000).ToList().Count > 0)
                        {
                            isShowDongCha = true;
                            var mid = Identity.CMSUser.MallIDList.Where(x => x >= 10000).FirstOrDefault();
                            if (mid > 0)
                            {
                                //url12 = "//crm.mp{0}.mallcoo.cn";
                                url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                            }
                            var mgroupID = Identity.GroupID;
                            if (mgroupID > 0)
                            {
                                url = "//mp{0}.mallcoo.cn/MallGroup/MallList?mgroupID=" + mgroupID;
                            }
                        }
                        else
                        {
                            url = "//cms.mp{0}.mallcoo.cn/";
                        }
                    }
                    break;
                default:
                    break;
            }

            //string url1 = (Identity.CMSUser.IdentityType== MPUserIdentity.Enum.CMSUserType.InnerUser || (Identity.CMSUser.MallIDList!=null && Identity.CMSUser.MallIDList.Count>0 && Identity.CMSUser.MallIDList.FirstOrDefault()>= 10000)) ? "//mp{0}.mallcoo.cn/Mall/List/" : "//cms.mp{0}.mallcoo.cn/";//运营中心
            string url2 = "//portal.mp{0}.mallcoo.cn/";//wifi管理
            string url3 = "//onebox.mp{0}.mallcoo.cn/";//数据通设备管理
            string url4 = "//sw.mp{0}.mallcoo.cn/";//探针设备管理
            string url5 = "";//蓝牙设备管理
            //string url6 = "//eyes.mp{0}.mallcoo.cn/";//猫眼商场运营分析
            //string url6 = "//me.mp{0}.mallcoo.cn/";//猫眼商场运营分析
            string url7 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/list/";//消费者画像
            string url8 = "//shop.mp{0}.mallcoo.cn/";//店铺分析
            string url10 = "//huodong.mp{0}.mallcoo.cn/";//活动平台
            string url11 = "//mp{0}.mallcoo.cn/a/customtools/";//接口监控
            string url13 = "//plugin.mp{0}.mallcoo.cn/";//服务市场
            string url15 = "//mp{0}.mallcoo.cn/a/ims/v2/list/";//IMS智能营销
            //string url16 = "//docs{0}.mallcoo.cn/open/";//开放平台
            string url16 = "//docs{0}.mallcoo.cn/support/Doc/Detail?docType=5";//文档平台-开放平台
            string customerInsightsUrl = "//mp{0}.mallcoo.cn/a/insight/list";//用户洞察
            string url19 = "//pro.jd.com/mall/active/25Uf6yCkNmqW8Rpc44C9Zn1RLHr3/index.html";//企业采购

            string c = "";
            switch (WebConfig.EnvironmentType)
            {
                case "0":
                    c = "-t";
                    break;
                case "1":
                    c = "-p";
                    break;
                case "2":
                    c = "";
                    break;
                default:
                    c = "-t";
                    break;
            }

            //更换成新版“商场管理页面”
            if (!string.IsNullOrWhiteSpace(url) && url.ToLower().Contains("/mall/list"))
            {
                url = "//mp{0}.mallcoo.cn/a/home/mall/list/";
            }
            if (!string.IsNullOrWhiteSpace(url) && url.Contains("/Mall/Index"))
            {
                url = url.Replace("/Mall/Index", "/a/home/mall/index");
            }

            ViewBag.Url1 = string.Format(url, c);
            ViewBag.Url2 = string.Format(url2, c);
            ViewBag.Url3 = string.Format(url3, c);
            ViewBag.Url4 = string.Format(url4, c);
            ViewBag.Url5 = string.Format(url5, c);
            ViewBag.Url6 = string.Format(url6, c);
            ViewBag.Url7 = string.Format(url7, c);
            ViewBag.Url8 = string.Format(url8, c);
            ViewBag.Url10 = string.Format(url10, c);
            ViewBag.Url11 = string.Format(url11, c);
            ViewBag.Url12 = string.Format(url12, c);
            ViewBag.Url13 = string.Format(url13, c);
            ViewBag.Url14 = string.Format(url14, c);
            ViewBag.Url15 = string.Format(url15, c);
            ViewBag.Url16 = string.Format(url16, c);
            ViewBag.Url17 = string.Format(url17, c);
            ViewBag.Url18 = "https://api-localdsp.jd.com/authorize/login";
            ViewBag.Url_dongchaditu = string.Format(url_dongchaditu, c);
            ViewBag.CustomerInsightsUrl  = string.Format(customerInsightsUrl, c);
            ViewBag.Url19 = url19;
            ViewBag.isShowDongCha = isShowDongCha;
            try
            {
                //判断是审计用户Url1跳转到日志中心
                if (Mc.Mall.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Mall.MP.WebSite.Util.PermissionList.NoneBusiness, 38) && !Identity.CMSUser.RoleIDList.Contains(1))
                {
                    long defaultMallId = 10008;
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Any())
                    {
                        defaultMallId = Identity.CMSUser.MallIDList.FirstOrDefault();
                    }
                    string urlBzlog = "http://bzlog.mp{0}.mallcoo.cn/BzLog/List?mallID=" + defaultMallId;
                    ViewBag.Url1 = string.Format(urlBzlog, c);
                }
            }
            catch
            {
                //出错不影响主逻辑
            }

            //发布平台列表
            var publishPlatform = await BasicDataDict.GetBasicDataList(((int)BasicDataType.PublishPlatform).ToString());
            //公告列表
            var List = await newsRepo.GetNoticeList("", null, false, Enum.Status.Normal, 1, 10);
            //应用列表


            //入口模板
            //ViewBag.PlatformTemplate = await templateRepo.GetAsync(x => x.TemplateID == "Platform");



            ViewBag.UserName = string.IsNullOrEmpty(Identity.CMSUser.NickName) ? Identity.CMSUser.Name : Identity.CMSUser.NickName;
            ViewBag.Avatar = string.IsNullOrEmpty(Identity.CMSUser.Avatar) ? "assets/img/icons/avatar1.jpg" : Mc.Web.Util.ImageUtility.GetPhotoByUrl(Identity.CMSUser.Avatar, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
            ViewBag.UserID = Identity.CMSUser.ID;
            ViewBag.MallID = 0;
            var MallSiteList = new List<MallSite>();
            if (Identity.CMSUser.IdentityType == CMSUserType.MallUser && Identity.CMSUser.MallIDList.Count > 0)
            {
                ViewBag.MallID = Identity.CMSUser.MallIDList[0];
                MallSiteList = await mallSiteRepo.GetList(ViewBag.MallID);
            }
            ViewBag.MallSiteList = MallSiteList;
            return View(List);
        }

        public JsonResult AtricleList(int pageIndex, int pageSize)
        {
            var url = WebConfig.Mallcoo_API + "News/List";
            Dictionary<string, string> paramers = new Dictionary<string, string>();
            paramers.Add("pi", pageIndex.ToString());
            paramers.Add("ps", pageSize.ToString());
            var reponse = Mc.Web.Util.HttpRequestHelper.GetResponse(url, paramers);
            JObject jodetail = JObject.Parse(reponse);
            if (jodetail != null)
            {
                return JsonResult(new { success = jodetail["m"].ToString(), err = jodetail["_e"].ToString(), data = jodetail["d"].ToString() });
            }
            else
            {
                return JsonResult(new { success = 0, err = "发生错误，获取数据失败！" });
            }

        }

        public ActionResult Config(long mallID, long groupID)
        {
            Dictionary<string, string> dicpara = new Dictionary<string, string>();
            dicpara.Add("mallID", mallID.ToString());
            dicpara.Add("shopID", "0");
            dicpara.Add("siteID", "2");
            dicpara.Add("currentPagesUrl", "Home/Config");
            dicpara.Add("appID", "5");
            dicpara.Add("groupID", groupID.ToString());
            dicpara.Add("resetSiteID", "0");
            dicpara.Add("resetHost", "");

            System.Net.CookieCollection cookiecoll = new System.Net.CookieCollection();


            var mp_session = System.Web.HttpContext.Current.Request.Cookies.Get("mp_session");
            if (mp_session != null)
            {
                cookiecoll.Add(new System.Net.Cookie(mp_session.Name, mp_session.Value, mp_session.Path, WebConfig.AuthDomain));
            }

            var res = Mc.Web.Util.HttpRequestHelper.GetResponse(WebConfig.SiteDomain_MPAuth + "API/Menu/", dicpara, cookies: cookiecoll);

            //var ss= new JsonResult();
            //ss.Data = res;
            //ss.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            //return ss;

            if (!string.IsNullOrEmpty(res))
            {
                JObject jodetail = JObject.Parse(res);
                if (!string.IsNullOrEmpty(jodetail["Code"].ToString()))
                {
                    if (jodetail["Code"].ToString() == "1")//成功
                    {
                        if (jodetail["Data"] != null)
                        {
                            var jumpUrl = jodetail["Data"]["FirstUrl"] != null ? jodetail["Data"]["FirstUrl"].ToString() : "";
                            if (!string.IsNullOrEmpty(jumpUrl))
                            {
                                return Redirect(jumpUrl);
                            }
                            else
                            {
                                if (groupID == 12)
                                {
                                    Util.CommonBLL.GotoPlugin(mallID);
                                }
                                else
                                {
                                    string PermissionMsg = "登录超时或没有此权限！";
                                    Util.CommonBLL.GotoError(1, PermissionMsg);
                                }
                            }
                        }

                    }

                }
            }
            return View();
        }

        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error()
        {
            return View();
        }

        public string GetResponse(string urlPath, IDictionary<string, string> parameters, int? timeout = null, string userAgent = "", System.Text.Encoding requestEncoding = null, System.Net.CookieCollection cookies = null, Action<string> action = null)
        {
            if (string.IsNullOrEmpty(urlPath))
                throw new ArgumentNullException("urlPath");
            if (requestEncoding == null)
                requestEncoding = System.Text.Encoding.UTF8;

            string res = "";
            string url = urlPath;
            System.Net.HttpWebRequest request = null;

            request = System.Net.WebRequest.Create(url) as System.Net.HttpWebRequest;

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.UserAgent = userAgent;

            if (timeout.HasValue)
                request.Timeout = timeout.Value;

            if (cookies != null)
            {
                request.CookieContainer = new System.Net.CookieContainer();
                request.CookieContainer.Add(cookies);
            }

            System.Text.StringBuilder buffer = new System.Text.StringBuilder();
            int i = 0;
            foreach (string key in parameters.Keys)
            {
                if (i > 0)
                {
                    buffer.AppendFormat("&{0}={1}", key, parameters[key]);
                }
                else
                {
                    buffer.AppendFormat("{0}={1}", key, parameters[key]);
                }
                i++;
            }
            var bufferStr = buffer.ToString();

            ////记录请求日志
            //Loger.GetInstance.LogInfo("----------------------------");
            //Loger.GetInstance.LogInfo(urlPath);
            //Loger.GetInstance.LogInfo(bufferStr);
            //Loger.GetInstance.LogInfo("----------------------------");
            if (action != null)
            {
                action(url + "?" + bufferStr);
            }
            byte[] data = requestEncoding.GetBytes(bufferStr);
            using (System.IO.Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
                stream.Close();
            }
            try
            {
                using (var response = (System.Net.HttpWebResponse)request.GetResponse())
                {
                    using (var sr = new System.IO.StreamReader(response.GetResponseStream(), System.Text.Encoding.UTF8))
                    {
                        res = sr.ReadToEnd();
                        sr.Close();
                    }
                    response.Close();
                }
            }
            catch (Exception ex)
            {
                //res = "{\"m\":-1,\"_e\":\"调用API时出错:" + ex.Message + "\"}";
                throw ex;
            }
            ////记录返回日志
            //Loger.GetInstance.LogInfo("----------------------------");
            //Loger.GetInstance.LogInfo(urlPath);
            //Loger.GetInstance.LogInfo(res);
            //Loger.GetInstance.LogInfo("----------------------------");
            return res;
        }
    }
}
