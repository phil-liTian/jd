using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class WYController : BaseController
    {

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult QRNavigator()
        {
            //return View();
            return View("QRNavigatorV2");

        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult List()
        {
            //return View();
            return View("ListV2");
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Result()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult HomeList()//首页定制组件 // 吾悦集团
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> SelfIntegral()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }


        static Raven.Rpc.HttpProtocol.RpcHttpClient client = null;

        /// <summary>
        /// 地图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floorID"></param>
        /// <returns></returns>
        public async Task<string> GetMap(long mallID, long floorID)
        {
            string url = string.Format("map/{0}_{1}", mallID, floorID);

            var mhost = "https://api-t.mallcoo.cn/";
            //if (WebConfig.IsPublished == false)
            //{
            //    mhost = "https://api.mallcoo.cn/";
            //}

            client = new Raven.Rpc.HttpProtocol.RpcHttpClient(mhost);
            var xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
            var xml2 = "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->";
            var doc = "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\"[]>";
            var svgxml = client.Invoke<string>(url);
            var svg = svgxml.Replace(xml, "").Replace(xml2, "").Replace(doc, "");

            if (!string.IsNullOrWhiteSpace(svg))
            {
                svg = svg.Insert(svg.IndexOf('>') + 1, "<g id=\"viewport\">").Replace("</svg>", "</g></svg>");
            }
            return svg;
        }


        #region 车位预约
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult ParkingReservationHome()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkingReservationOrderList()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkingReservationRenewOrder()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkingReservationDetail()
        {
            return View();
        }

        #endregion

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult IntelligentToilet()
        {
            return View();
        }

    }
}