using Mc.CacheEntity;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            HomeIndexAllResponse result = GetHomeIndexPageAll();
            if (result.Data == null)
            {
                return RedirectToAction("index", "Error", new { msg = "数据不存在" });
            }
            //是否是全屏
            ViewBag.IndexFullScreen = (result.Data.IndexPage != null && result.Data.IndexPage.IsFullScreen) ? "1" : "0";

            //是否是第三方首页
            var isThirdIndexUrl = false;
            if (result.Data.IndexPage != null && result.Data.IndexPage.PageTemplateStyle == PageTemplateStyle.ThirdIndex && !string.IsNullOrWhiteSpace(result.Data.IndexPage.ThirdIndexUrl))
            {
                isThirdIndexUrl = true;
            }
            ViewBag.IsThirdIndexUrl = isThirdIndexUrl;
            ViewBag.PageData = result.Data;
            ViewBag.JsonData = JsonConvert.SerializeObject(result.Data);
            return View();
        }

        private HomeIndexAllResponse GetHomeIndexPageAll()
        {
            HomeIndexAllResponse response = new HomeIndexAllResponse();
            response.Data = new HomeModel();
            PlatForm pf = PlatForm.WeiXin;
            if (Request.IsFromAli())
            {
                pf = PlatForm.Ali;
            }
            //cache
            var cache = Mc.Mall.Cache.IndexPageCache.Instance.GetJsonHome(MallID, pf, Enum.PageBuild.PageType.IndexPage);
            if (cache != null)
            {
                var ipString = Newtonsoft.Json.JsonConvert.SerializeObject(cache);
                response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<HomeModel>(ipString);
            }
            else//读取数据库内的数据
            {
                Mall.Service.ContractModel.GetPageJsonRequest request = new Mall.Service.ContractModel.GetPageJsonRequest();
                request.MallID = MallID;
                request.Platform = pf;
                request.PageType = Enum.PageBuild.PageType.IndexPage;
                //response = MallAPIClient.GetInstance.GetIndexAll_toKey(request);
                var result = Mc.Mall.Client.APIClient.GetInstance.GetPage(request);
                var ipString = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                response = Newtonsoft.Json.JsonConvert.DeserializeObject<HomeIndexAllResponse>(ipString);


                if (response.Code == 1 && response.Data != null)
                {
                    var hiString = Newtonsoft.Json.JsonConvert.SerializeObject(response.Data);
                    var homeCE = Newtonsoft.Json.JsonConvert.DeserializeObject<IndexPageTotal_CE>(hiString);
                    homeCE.MallID = MallID;
                    homeCE.PlatForm = pf;
                    homeCE.PageType = Enum.PageBuild.PageType.IndexPage;

                    Mc.Mall.Cache.IndexPageCache.Instance.SetJsonHome(homeCE);//存cache
                }
            }

            if (response == null || response.Code != 1 || response.Data == null)
            {
                return response;
            }

            GetMallRequest reqMall = new GetMallRequest()
            {
                ID = MallID
            };
            var resMall = new MallAPIClient().GetMallNameByMid(reqMall);
            if (resMall != null && resMall.Code == 1 && resMall.Data != null)
            {
                response.Data.IndexPage.MallName = resMall.Data.MallName;
            }

            return response;
        }
    }
}