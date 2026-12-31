using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.WebSite.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class YYTCController : BaseController
    {
        // GET: YYTC 无锡榆樾天成
       // [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MiddlePage(string mobile, string redirectUrl, string timestamp, string sign)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                ViewBag.Message = "参数异常手机号为空";
            }
            if (string.IsNullOrWhiteSpace(redirectUrl))
            {
                ViewBag.Message = "参数异常目标链接为空";
            }
            if (string.IsNullOrWhiteSpace(timestamp))
            {
                ViewBag.Message = "参数异常链接超时";
            }
            if (string.IsNullOrWhiteSpace(sign))
            {
                ViewBag.Message = "参数异常签名为空";
            }
            if (string.IsNullOrWhiteSpace(ViewBag.Message))
            {
                var configStr = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest
                {
                    MallID = MallID,
                    ConfigKey = "YYTC_MiddlePage_Config"
                });
                if (configStr != null && configStr.Data != null)
                {
                    try
                    {
                        var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(configStr.Data.ConfigValue) as JObject;
                        var time = configObj.Value<string>("timestamp");
                        var deskey = configObj.Value<string>("deskey");
                        if (!string.IsNullOrWhiteSpace(timestamp) && int.Parse(time) > 0)
                        {
                            string nowtime = DateTime.Now.ToMilliseconds();
                            if (long.Parse(timestamp) + long.Parse(time) * 60 * 1000 < long.Parse(nowtime))
                            {
                                //链接时间，非有效期内链接
                                ViewBag.Message = "链接已过期";
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(sign) && !string.IsNullOrWhiteSpace(mobile) && !string.IsNullOrWhiteSpace(redirectUrl))
                        {
                            //各参数 MD5 ，校验
                            //1、解析mobile
                            var m = mobile.DES64Decrypt(HttpUtility.UrlDecode(deskey));
                            //2、解析redirectUrl
                            var r = HttpUtility.UrlDecode(redirectUrl);
                            //3、md5,校验签名
                            StringBuilder sb = new StringBuilder();
                            sb.Append($"timestamp={timestamp}&");
                            sb.Append($"mobile={m}&");
                            sb.Append($"redirectUrl={r}");
                            ViewBag.sb = sb.ToString();
                            string s = sb.ToString().ToMd532();
                            ViewBag.s = sb.ToString();
                            if (sign != s)
                            {
                                ViewBag.Message = "参数异常校验失败";
                            }
                            ViewBag.Mobile = m;
                            ViewBag.RedirectUrl = r;
                        }
                    }
                    catch
                    {
                        ViewBag.Message = "参数异常";
                    }
                }
            }
            return View();
        }
    }
}