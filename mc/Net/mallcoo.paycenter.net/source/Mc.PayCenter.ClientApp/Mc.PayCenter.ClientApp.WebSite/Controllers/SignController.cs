using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 签约相关页面
    /// </summary>
    public class SignController : BaseController
    {
        /// <summary>
        /// 白条分期签约地址
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> JdaResult(string id)
        {
            string isSignString = GetValue("actStatus");
            string returnUrl = "/Home/Error?errorMessage=";
            bool isSign = isSignString == "1";
            //如果已经签约
            var request = new Protocol.AccountSignCallbackRequest()
            {
                Notify = $"{MallID}|{id}|{isSign.ToString()}",
                PayChannel = (int)PayChannel.JdaWhiteBill
            };
            var result = await PayService.Instance.SignCallbackAsync(request);
            if (result.Code == 1)
            {
                returnUrl = result.Data.ReturnUrl;
            }
            else
            {
                returnUrl += result.Message;
            }

            return Redirect(returnUrl);
        }


        private  string GetValue( string key)
        {
            var request = Request;

            if (request == null || string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }
            string value = string.Empty;
            try
            {
                value = request.Query?[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.RouteValues?[key]?.ToString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.HasFormContentType? request.Form?[key]:string.Empty;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
                value = request.Cookies?[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value ?? string.Empty;
                }
            }
            catch
            {
            }
            return value ?? string.Empty;
        }
    }
}