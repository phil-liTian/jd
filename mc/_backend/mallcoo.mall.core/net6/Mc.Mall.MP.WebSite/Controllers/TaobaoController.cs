using Mc.Mall.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    
    public class TaobaoController : BaseController
    {
        // GET: Taobao
        public ActionResult Auth()
        {
            var mallID = Identity.MallID;
            string code = Request.Query["code"];

            //换取access_token
            var err = "";
            try
            {
                if (!string.IsNullOrEmpty(code))
                {
                    var res = Mc.TaobaoProxy.Client.APIClient.GetInstance.Auth(new TaobaoProxy.ContractModel.Request.AuthRequest
                    {
                        MallID = mallID,
                        Code = code
                    });

                    if (res.Code == TaobaoProxy.ContractModel.CodeEnum.Success)
                    {
                        err = res.Message;
                    }
                    else
                    {
                        err = res.Message;
                    }
                }
                else
                {
                    err = $"未收到code; {Request.Query["error"]}; {Request.Query["error_description"]}";
                }
            }
            catch(Exception ex)
            {
                err = "异常：" + ex.Message;
            }

            return RedirectToAction("WeixinEmpower", "Weixin", new { mallID = mallID, taobaoAuthSuccess = err, groupID = 8 });
        }
        /// <summary>
        /// 取消授权
        /// </summary>
        /// <returns></returns>
        public JsonResult CalcelAuth()
        {
            long id = string.IsNullOrEmpty(Request.Query["id"])?0:long.Parse(Request.Query["id"]);
            long mallID = string.IsNullOrEmpty(Request.Query["mallid"]) ? 0 : long.Parse(Request.Query["mallid"]);
            var res = Mc.TaobaoProxy.Client.APIClient.GetInstance.CancelAuth(new TaobaoProxy.ContractModel.Request.CancelAuthRequest
            {
                Id = id,
                MallID = mallID
            });
            return Json(res);
        }

        /// <summary>
        /// 获取授权跳转地址
        /// </summary>
        public JsonResult GetAuthUrl()
        {
            var mallID = Identity.MallID;
            var redirect_url = $"http://mp{WebConfig.EnvironmentDomainFlag}.mallcoo.cn/taobao/auth/?mallID={mallID}";
            var url = "https:" + $"//oauth.taobao.com/authorize?response_type=code&client_id={WebConfig.TaobaoIsvAppID}&redirect_uri={redirect_url}";

            if (WebConfig.IsTaobaoSand)
            {
                url = GetAuthUrl_Sand(mallID, redirect_url);
            }
            return Json(new { url = url });
        }

        /// <summary>
        /// 沙箱url
        /// </summary>
        private string GetAuthUrl_Sand(long mallID, string redirect_url)
        {
            return "http:" + $"//oauth.tbsandbox.com/authorize?response_type=code&client_id={WebConfig.TaobaoIsvAppID_Sand}&redirect_uri={redirect_url}";
        }

        /// <summary>
        /// 淘宝授权信息
        /// </summary>
        public static Models.TaobaoAuthInfoViewModel GetAuthInfo(long mallID)
        {
            var taobaoIsAuthorized = false;
            var taobaoAppInfo = "";
            long? id = 0;
            try
            {
                var taobaoRes = Mc.TaobaoProxy.Client.APIClient.GetInstance.GetAuthInfo(new TaobaoProxy.ContractModel.Request.RequestModel
                {
                    MallID = mallID
                });
                if (taobaoRes.Code == TaobaoProxy.ContractModel.CodeEnum.Success && taobaoRes.Data != null)
                {
                    taobaoIsAuthorized = taobaoRes.Data.IsAuthorized;
                    taobaoAppInfo = taobaoRes.Data.TaobaoUserNick;
                    id = taobaoRes.Data.Id;
                }
            }
            catch(Exception e)
            {
            }

            var vm = new Models.TaobaoAuthInfoViewModel()
            {
                ID =  id,
                AppInfo = taobaoAppInfo,
                IsAuthorized = taobaoIsAuthorized
            };

            return vm;
        }
    }
}