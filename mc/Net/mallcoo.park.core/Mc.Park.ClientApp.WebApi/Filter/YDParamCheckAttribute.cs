using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using ArxOne.MrAdvice.Threading;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.Park.ClientApp.WebApi.Filter
{
    /// <summary>
    /// YD 验签
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class YDParamCheckAttribute : ActionFilterAttribute, IActionFilter
    {
        private const string appKey = "fygs210HtTK86vASPz";
        private string appSecret = "D2EmYaNb8RCtnEDMW6bqoXx7yna5WSZR";
        private string timeStamp = string.Empty;
        private string sign = string.Empty;
        private static readonly string key = "enterTime";
        private static readonly string header = "header";
        private static readonly string parms = "parms";

        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate next)
        {
            //记录进入请求的时间
            actionContext.HttpContext.Items[key] = DateTime.Now.ToString();
            actionContext.HttpContext.Items[header] = actionContext.HttpContext.Request.Headers;
            var request = actionContext.HttpContext.Request;
            string url = request.GetDisplayUrl();
            string controllerName = actionContext.RouteData.Values["controller"] + "";
            string actionName = actionContext.RouteData.Values["Action"] + "";

            var headers = request.Headers;
            var responseError = new YiDongResponseModel() { ResultCode = "402", Message = $"签名验证失败" };
            var _sign = string.Empty;
            var _secret = string.Empty;

            var parameters = new Dictionary<string, string>();

            if (actionContext.HttpContext.Request.Method == HttpMethod.Post.ToString())
            {
                var actionArguments = actionContext.ActionArguments["request"];
                var properties = actionArguments.GetType().GetProperties();
                foreach (var item in properties)
                {
                    if (item.Name.Equals("Header") || (item.Name.ToLower() == "Sign".ToLower())|| (item.Name.ToLower() == "filedMsg".ToLower()))
                    {
                        if (item.Name.ToLower() == "Sign".ToLower())
                        {
                            _sign = item.GetValue(actionArguments).ToString();
                        }
                        else if (item.Name.ToLower() == "filedMsg".ToLower())
                        {
                            var filedMsg = System.Web.HttpUtility.UrlDecode(item.GetValue(actionArguments).ToString());
                            var paramGet = filedMsg.Split('|');
                            long mallID = 0;
                            if (paramGet.Length > 1)
                            {
                                long.TryParse(paramGet[0], out mallID);
                            }
                            if (mallID == 0)
                            {
                                actionContext.Result = new JsonResult(new YiDongResponseModel() { ResultCode = "402", Message = $"mallID解析失败" });
                                return;
                            }
                            _secret = await GetSecret(mallID);
                            if (string.IsNullOrWhiteSpace(_secret))
                            {
                                actionContext.Result = new JsonResult(new YiDongResponseModel() { ResultCode = "402", Message = $"secret解析失败" });
                                return;
                            }
                        }
                        continue;
                    }
                    if (item.GetValue(actionArguments) != null && !item.GetValue(actionArguments).ToString().Equals(""))
                    {
                        parameters.Add(item.Name, item.GetValue(actionArguments).ToString());
                    }
                    else
                    {
                        parameters.Add(item.Name, "");
                    }
                }
            }
            else
            {
                actionContext.Result = new JsonResult(responseError);
                return;
            }
            actionContext.HttpContext.Items[parms] = JsonConvert.SerializeObject(parameters);
            var signStr = GetSign(parameters, _secret);
            if (_sign.ToUpper() != signStr.ToUpper())
            {
                actionContext.Result = new JsonResult(responseError);
                string resTemp = string.Empty;
                try
                {
                    var responseErrorT = new PorscheResponseModel() { Code = 402, Message = $"签名{signStr}验证失败{_sign}" };
                    resTemp = Newtonsoft.Json.JsonConvert.SerializeObject(responseErrorT);
                }
                catch (Exception)
                {
                }
                await Insert(request, resTemp, url, controllerName, actionName);
                return;
            }

            await base.OnActionExecutionAsync(actionContext, next);
        }
        public override void OnActionExecuted(ActionExecutedContext actionExecutedContext)
        {
            long mid = 0;
            var request = actionExecutedContext.HttpContext.Request;
            string url = request.GetDisplayUrl();
            string controllerName = actionExecutedContext.RouteData.Values["controller"] + "";
            string actionName = actionExecutedContext.RouteData.Values["action"] + "";
            string resTemp = string.Empty;
            try
            {
                var resContent = ((Microsoft.AspNetCore.Mvc.ObjectResult)actionExecutedContext.Result).Value;
                resTemp = Newtonsoft.Json.JsonConvert.SerializeObject(resContent);
            }
            catch (Exception)
            {
            }
            Insert(request, resTemp, url, controllerName, actionName).GetResult();

            base.OnActionExecuted(actionExecutedContext);
        }

        private async Task<string> GetSecret(long mallID)
        {
            try
            {
                return await YDBonusService.GetSecret(mallID);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private async Task Insert(HttpRequest request, string response, string url, string controllerName, string actionName)
        {
            try
            {
                var ret = response;
                //if (response != null)
                //    ret = await response.Content.ReadAsStringAsync();
                var call = new Mc.Park.Entity.ParkExternCall();
                call.StartTime = request.HttpContext.Items[key].ToString();
                call.Url = url;
                call.Method = $"{controllerName}/{actionName}";
                call.Request = request.HttpContext.Items[header].ToString() + "\n" + request.HttpContext.Items[parms].ToString();
                call.Response = ret;
                call.EndTime = DateTime.Now.ToString();
                call.CreateTime = DateTime.Now;
                call.Mills = (long)(call.CreateTime - DateTime.Parse(call.StartTime)).TotalMilliseconds;
                call.IsSuccess = true;
                await PorscheService.AddExternCall(call);
            }
            catch (Exception ex)
            {

            }
        }

        public string GetSign(IDictionary<string, string> parameters, string _secret)
        {
            SortedDictionary<string, string> sortedDict = new SortedDictionary<string, string>(parameters);
            IEnumerator<KeyValuePair<string, string>> dem = sortedDict.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder data = new StringBuilder("");
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    data.Append(key).Append("=").Append(value).Append("&");
                }
            }
            data.Remove(data.Length - 1, 1);
            data.Append($"&key={_secret}");

            string sign = MD5Encrypt(data.ToString());
            return sign;
        }

        private string MD5Encrypt(string pwd)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.UTF8.GetBytes(pwd);
            byte[] md5data = md5.ComputeHash(data);
            md5.Clear();
            string str = "";
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }
            return str;
        }
    }
}
