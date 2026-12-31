using Mallcoo.LiteApp.API.Client;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class ShortController : Controller
    {
        /// <summary>
        /// 默认页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Index(string ShortKey)
        {
            try
            {
                if (string.IsNullOrEmpty(ShortKey))
                {
                    ViewBag.errorMessage = "参数异常";
                }
                else
                {
                    var ShortKeyList = ShortKey.Split("=");

                    var result = await LiteAppServiceClient.GetInstance.GetWxaShortCodeOrignAsync(new Service.ContractModel.GetWxaShortCodeOrignRequest()
                    {
                        Key = long.Parse(ShortKeyList[1]),
                        MallId = long.Parse(ShortKeyList[0].Substring(0, ShortKeyList[0].Length-3)),
                        NewScheme = false
                    });
                    if (result.Code == Code.ApiReponseCode.Success && result.Data != null)
                    {
                        return Redirect(result.Data.OrignText);
                    }
                    else 
                    {
                        ViewBag.errorMessage = "调用接口失败："+Newtonsoft.Json.JsonConvert.SerializeObject(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.errorMessage = ex.Message;
            }
            //跳转默认页面
            return View();
        }
    }
}
