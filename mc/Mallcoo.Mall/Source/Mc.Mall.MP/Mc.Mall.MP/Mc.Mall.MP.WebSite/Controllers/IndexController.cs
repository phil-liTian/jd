using Mc.Mall.ClientApp.WebSite.Filters;
using Mc.Mall.MP.Repository;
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
    [TracingLog]
    public class IndexController : BaseController
    {
        private static NewsRepo newsRepo = RepositoryContainer.Resolve<NewsRepo>();
        public async Task<ActionResult> Index()
        {
            var list=await newsRepo.GetList("", 1, Mc.Mall.Enum.Status.Normal, 1, 4);


            string url1 = "http://mp{0}.mallcoo.cn/";//运营中心
            string url2 = "http://portal{0}.mallcoo.cn/portal";//wifi管理
            string url3 = "http://posbox{0}.mallcoo.cn/posbox";//数据通设备管理
            string url4 = "http://sw.mp{0}.mallcoo.cn/";//探针设备管理
            string url5 = "";//蓝牙设备管理
            string url6 = "http://eyes.mp{0}.mallcoo.cn/";//猫眼商场运营分析
            string url7 = "http://person.mp{0}.mallcoo.cn/";//消费者画像
            string url8 = "http://shop.mp{0}.mallcoo.cn/";//店铺分析


            string c = "";string p = "";
            switch (WebConfig.EnvironmentType)
            {
                case "0":
                    c = "-t";
                    p = "-p";
                    break;
                case "1":
                    c = "-p";
                    p = "-p";
                    break;
                case "2":
                    c = "";
                    p = "";
                    break;
                default:
                    c = "-t";
                    p = "-p";
                    break;
            }
            ViewBag.Url1 = string.Format(url1, c);
            ViewBag.Url2 = string.Format(url2, p);
            ViewBag.Url3 = string.Format(url3, p);
            ViewBag.Url4 = string.Format(url4, p);
            ViewBag.Url5 = string.Format(url5, p);
            ViewBag.Url6 = string.Format(url6, c);
            ViewBag.Url7 = string.Format(url7, p);
            ViewBag.Url8 = string.Format(url8, p);
            ViewBag.NewsList = list;
            ViewBag.UserName = string.IsNullOrEmpty(Identity.CMSUser.NickName) ? Identity.CMSUser.Name : Identity.CMSUser.NickName;

            return View();
        }

        public JsonResult AtricleList(int pageIndex,int pageSize)
        {
            var url = WebConfig.Mallcoo_API+"News/List";
            Dictionary<string, string> paramers = new Dictionary<string, string>();
            paramers.Add("pi", pageIndex.ToString());
            paramers.Add("ps", pageSize.ToString());
            var reponse = Mc.Web.Util.HttpRequestHelper.GetResponse(url, paramers);
            JObject jodetail = JObject.Parse(reponse);
            if (jodetail != null)
            {
                return JsonResult(new { success = jodetail["m"].ToString(), err = jodetail["_e"].ToString() ,data= jodetail["d"].ToString() });
            }
            else
            {
                return JsonResult(new { success = 0, err = "发生错误，获取数据失败！" });
            }

        }

    }
}