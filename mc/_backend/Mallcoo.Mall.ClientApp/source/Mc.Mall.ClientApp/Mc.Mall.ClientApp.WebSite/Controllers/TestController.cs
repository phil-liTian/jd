using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class TestController : BaseController
    {
        //static TestService testService = new TestService();

        public ActionResult Invoke()
        {
            return Content("OK");
        }

        // GET: Test
        public ActionResult Index()
        {
            try
            {
                //var redirect_uri = Mobile.WebSite.Util.BasicWebConfig.SiteDomain_Home + Request.RawUrl;

                //var a = Request.Url.AbsolutePath;
                //var b = Request.Url.AbsoluteUri;
                //var c = Request.RawUrl;

                //var p = Request.Url.ToString();

                //var a = Util.APIClient.GetInstance.GetMpPayConfig(10034, Enum.PayTarget.MMall);

                //var request = new OPService.ContractModel.IsAuthorizedRequest()
                //{
                //    appID = "wx5a704310f4b853d1 ",
                //    MallID = 10034
                //};
                //var resx = Mc.OPService.Client.APIClient.GetInstance.IsAuthorized(request);
            }
            catch (Exception ex) { }


            return View();
        }

        public ActionResult WXOpenLaunchWeapp()
        {
            return View();
        }

        public ActionResult WX()
        {
            return View();
        }

        public ActionResult Tem()
        {
            return View();
        }

        /// <summary>
        /// 给运营编码URL用，别删除
        /// </summary>
        /// <returns></returns>
        public ActionResult EncodeURIComponent()
        {
            return View();
        }

        /// <summary>
        /// Https页面嵌套Http页面 测试
        /// </summary>
        /// <returns></returns>
        public ActionResult HttpsIframeHttp()
        {
            return View();
        }

        public ActionResult Test()
        {
            var aa = Mc.Mall.ClientApp.WebSite.Util.Config.HeaderbgTag;
            return View();
        }
    }
}