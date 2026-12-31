using Mallcoo.LiteApp.API.Client;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;


namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class RedirectController : BaseController
    {
        /// <summary>
        /// 小程序跳转第三方小程序
        /// 这个功能新增一个特性，用了跳转小程序的地址，给H5使用，给外部的H5使用
        /// </summary>
        /// <returns></returns>
        public ActionResult NavigateToMiniProgram()
        {
            string redirectUrl = Request.Query["redirectUrl"];
            return View(model: redirectUrl);
        }

        /// <summary>
        /// 通用码地址
        /// </summary>
        /// <returns></returns>
        public ActionResult NavigateToSourceSite()
        {
            //m.mallcoo.cn/a/tuan/10008/tuan/index ==> m.mallcoo.cn/a/code/18/tuan/10008/tuan/index
            string sourceUrl = string.Empty;
            if ((Request.Path.Value.Contains("park") && Request.Path.Value.Contains("/peaceCode/")) )
            {
                sourceUrl = new Regex("^/\\d*/").Replace(Request.Path.Value, "/v/");
                sourceUrl= new Regex("/\\d*/").Replace(sourceUrl, "/");
            }
            else if ((Request.Path.Value.Contains("/general/") && Request.Path.Value.Contains("/generalcode/")))
            {
                sourceUrl = new Regex("^/\\d*/").Replace(Request.Path.Value, "/v/");
                sourceUrl = new Regex("/\\d*/").Replace(sourceUrl, "/");
            }
            else if (Request.Path.Value.Contains("mallcoopay")|| Request.Path.Value.Contains("general"))
            {
                sourceUrl = new Regex("^/\\d*/").Replace(Request.Path.Value, "/v/");
            }
            else
            {
                sourceUrl = new Regex("^/\\d*/").Replace(Request.Path.Value, "/a/");
            }

            return Redirect(sourceUrl+Request.QueryString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="env"></param>
        /// <returns></returns>
        public ActionResult NotThisEnv(int env)
        {
            //解析env中未选择的环境，10进制转4进制，按组拆分，得出所没有选择的环境，第二位带代表是否选择
            string result = RadixConvert(Convert.ToUInt64(env), 2);
            result = result.PadLeft(6, '0');
            var yunshanfu = result.Substring(0, 2);
            var alipay = result.Substring(2, 2);
            var weixinMini = result.Substring(4, 2);
            List<string> desc = new List<string>();
            if (weixinMini.EndsWith("1"))
            {
                desc.Add("微信");
            }
            if (alipay.EndsWith("1"))
            {
                desc.Add("支付宝");
            }
            if (yunshanfu.EndsWith("1"))
            {
                desc.Add("云闪付");
            }
            return View("NotThisEnv", model: string.Join("、", desc));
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





        /// <summary>
        /// 自动跳转链接
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> NavigateAuto(long mid, long id)
        {
            var result = await LiteAppServiceClient.GetInstance.GetWxaShortCodeOrignAsync(new Service.ContractModel.GetWxaShortCodeOrignRequest()
            {
                Key = id,
                MallId = mid,
                NewScheme = true
            });
            if (result.Code == Code.ApiReponseCode.Success && result.Data != null)
            {
                return Redirect(result.Data.OrignText);
            }
            //跳转默认页面
            return RedirectToAction("Index", "OldVersion");
        }
        /// <summary>
        /// 小程序跳转第三方小程序
        /// 这个功能新增一个特性，用了跳转小程序的地址，给H5使用，给外部的H5使用
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> index(long mid,string shortKey)
        {
            try
            {
                if (string.IsNullOrEmpty(shortKey))
                {
                    ViewBag.errorMessage = "参数异常";
                }
                else
                {
                    var result = await LiteAppServiceClient.GetInstance.GetWxaShortCodeOrignAsync(new Service.ContractModel.GetWxaShortCodeOrignRequest()
                    {
                        Key = long.Parse(shortKey),
                        MallId = mid,
                        NewScheme = false
                    });
                    if (result.Code == Code.ApiReponseCode.Success && result.Data != null)
                    {
                        ViewBag.redirectUrl = result.Data.OrignText;
                    }
                    else
                    {
                        ViewBag.errorMessage = "调用接口失败：" + Newtonsoft.Json.JsonConvert.SerializeObject(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.errorMessage = ex.Message;
            }
            return View();
        }
    }
}