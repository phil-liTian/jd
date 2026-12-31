using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult Test()
        {
            string redirectUrl = Request.Query["redirectUrl"];
            return View(model: redirectUrl);
        }

        /// <summary>
        /// 提供universal link的功能
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult UniversalLink(long mid)
        {
            var txt = "{\"applinks\": {\"apps\": [], \"details\": [{ \"appID\": \"BD4LPZ5AK5.com.aiguang.mallcoo.yod\", \"paths\": [ \"*\" ] }  ] }}";
            if (mid == 12317)
            {
                txt = "{\"applinks\": {\"apps\": [], \"details\": [{ \"appID\": \"BD4LPZ5AK5.com.aiguang.mallcoo.yod\", \"paths\": [ \"*\" ] } ] }}";

            }
            if (mid == 12450)
            {
                txt = "{\"applinks\": {\"apps\": [],\"details\": [{ \"appID\": \"BD4LPZ5AK5.com.mallcoo.aiguang.yod\",\"paths\": [ \"*\" ]}] }}";

            }
            return Json(Newtonsoft.Json.JsonConvert.DeserializeObject<UniversalLinkEntity>(txt));
        }

        public class UniversalLinkEntity
        {
            public AppLink applinks { get; set; }

            public class AppLink
            {
                public List<String> apps { get; set; }
                public List<AppLinkDetail> details { get; set; }

                public class AppLinkDetail
                {
                    public string appID { get; set; }
                    public List<string> paths { get; set; }
                }
            }
        }

        /// <summary>
        /// 认证文件
        /// </summary>
        /// <param name="auth"></param>
        /// <returns></returns>
        public async Task<ActionResult> Code2Identity(string auth)
        {
            string result = "";
            GetAuthFileRequest request = new GetAuthFileRequest
            {
                Name = auth
            };
            var res = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetAuthFileAsync(request);
            if (res != null && res.Code == ApiReponseCode.Success && res.Data != null && !string.IsNullOrEmpty(res.Data.Name))
            {
                result = res.Data.AuthContent;
            }
            return Content(result);
        }

        /// <summary>
        /// 通用码地址
        /// https://m-t.mallcoo.cn/a/code2/17/158/10008/1/tuan/tuan/index  ==》https://m-t.mallcoo.cn/a/tuan/10008/tuan/index
        /// </summary>
        /// <returns></returns>
        public ActionResult NavigateToSourceSite2(int env, int other, string type, string business, long mid)
        {
            string sourceUrl = string.Empty;

            bool gotoNotEvn = false;
            if (other == 0)
            {
                if (Request.IsFromWeiXin() && checkEnv(env, 1))
                {
                    gotoNotEvn = false;
                }
                else if (Request.IsFromAli() && checkEnv(env, 2))
                {
                    gotoNotEvn = false;
                }
                else
                {
                    gotoNotEvn = true;
                }
            }
            if (gotoNotEvn)
            {
                return Redirect($"/a/liteapp/{mid}/NotThisEnv?env={env}");
            }
            return Redirect(getRedirectUrl(Request.GetEncodedUrl(), business, mid, type));
        }

        private string RadixConvert(ulong Val, int TargetRadix = 0, string BaseChar = "0123456789ABCDEFGHJKLMNPQRSTUVWXYZ")
        {
            if (TargetRadix == 0 && BaseChar.Length == 0) return "长度与基数不能同时为零";
            if (TargetRadix <= 0) TargetRadix = BaseChar.Length;
            List<string> r = new List<string>();
            do
            {
                ulong y = Val % (ulong)TargetRadix;
                r.Add(BaseChar[Convert.ToInt32(y)].ToString());
                Val = Convert.ToUInt64(Math.Floor(Val / (decimal)TargetRadix));
            } while (Val > 0);
            r.Reverse();
            return string.Join("", r.ToArray());
        }

        private bool checkEnv(int env, int type)
        {
            string result = RadixConvert(Convert.ToUInt64(env), 2);
            result = result.PadLeft(6, '0');
            var yunshanfu = result.Substring(0, 2);
            var alipay = result.Substring(2, 2);
            var weixinMini = result.Substring(4, 2);
            List<string> desc = new List<string>();
            if (weixinMini.EndsWith("1") && type == 1)
            {
                return true;
            }
            if (alipay.EndsWith("1") && type == 2)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取通用码跳转地址
        ///  http://liteapp.m-t.mallcoo.cn/21/153/10307/1/v/mallcoopay/check/orderList?mid=10307
        ///  https://m-t.mallcoo.cn/a/code2/21/153/10307/1/v/mallcoopay/check/orderList?mid=10307</summary>
        ///  https://m-t.mallcoo.cn/v/mallcoopay/check/orderList?mid=10307<param name="commonCode"></param>
        /// <returns></returns>
        private string getRedirectUrl(string commonCode, string business, long mallId, string type)
        {
            if (type == "v")
            {
                return new Regex("^/\\d*/\\d*/\\d{5}/\\d/\\w/\\w*/").Replace(commonCode, "/" + type + "/" + business + "/");
            }
            return new Regex("^/\\d*/\\d*/\\d{5}/\\d/\\w/\\w*/").Replace(commonCode, "/" + type + "/" + business + "/" + mallId + "/");
        }
        /// <summary>
        /// 认证文件
        /// </summary>
        /// <param name="auth"></param>
        /// <returns></returns>
        public async Task<ActionResult> CodeV2Identity(string auth)
        {
            string result = auth;
            GetAuthFileRequest request = new GetAuthFileRequest
            {
                Name = auth
            };
            var res = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetAuthFileAsync(request);
            if (res != null && res.Code == ApiReponseCode.Success && res.Data != null && !string.IsNullOrEmpty(res.Data.Name))
            {
                result = res.Data.AuthContent;
            }
            return Content(result);
        }
        /// <summary>
        /// park兼容
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public  ActionResult CoderPark(long mid) {
            // 获取完整的原始请求地址
            var originalUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host + HttpContext.Request.Path + HttpContext.Request.QueryString;
            originalUrl= originalUrl.Replace("4", "v");
            originalUrl = originalUrl.Replace("&amp;", "&");
            ViewBag.OriginalUrl = originalUrl;
            //跳转默认页面
            return View();
        }
    }
}