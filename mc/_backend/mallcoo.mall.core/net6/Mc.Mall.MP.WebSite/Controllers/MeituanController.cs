using Mc.Mall.MP.WebSite.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 美团
    /// </summary>
    public class MeituanController : BaseController
    {
        public const string StateKey = "meituan_state";

        public JsonResult GetMeituanAuthUrl()
        {
            var mallID = Identity.MallID;
            var encode_redirect_url = HttpUtility.UrlEncode(GetMeituanCallbackUrl(mallID));
            var url = $"https://" + $"e.dianping.com/dz-open/merchant/auth?app_key={WebConfig.MeituanIsvAppKey}&state={StateKey}&redirect_url={encode_redirect_url}";
            return Json(new { success = true, url = url });
        }

        /// <summary>
        /// 获取新美大授权信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<MeituanAuthInfoViewModel> GetAuthInfo(long mallID)
        {
            MeituanAuthInfoViewModel meituanViewModel = null;
            try
            {
                var mtRes = await Mc.MeiTuan.APIClient.GetInstance.GetAppKeyAsync(new MeiTuan.ContractModel.AppKeyRequest()
                {
                    MallID = mallID
                });

                var meiTuanAuthInfo = (mtRes?.Data?.Status == MeiTuan.Status.Normal) ? mtRes.Data : null;
                if (meiTuanAuthInfo != null)
                {
                    var isExpired = meiTuanAuthInfo.IsExpired;
                    meituanViewModel = new MeituanAuthInfoViewModel
                    {
                        BID = meiTuanAuthInfo.BID,
                        IsAuthorized = true,
                        IsExpired = isExpired,
                        IsAboutToExpired = (!isExpired && meiTuanAuthInfo.RemainRefreshCount < 3),//未过期，且刷新次数小于3次则为即将过期
                    };
                }
            }
            catch { }

            if (meituanViewModel == null)
            {
                meituanViewModel = new MeituanAuthInfoViewModel();
            }
            if (meituanViewModel.IsAuthorized)
            {
                meituanViewModel.StatusDescription = "已绑定授权";
                if (meituanViewModel.IsExpired)
                {
                    meituanViewModel.StatusDescription = "已过期";
                    meituanViewModel.StatusCss = "background-color: #aaa !important;";
                }
                else if (meituanViewModel.IsAboutToExpired)
                {
                    meituanViewModel.StatusDescription = "即将过期";
                    meituanViewModel.StatusCss = "background-color: #fcb322 !important;";
                }
            }

            return meituanViewModel;
        }

        public static string AuthrizeMeituan(long mallID, BaseController that)
        {
            string msg = "";
            try
            {
                string auth_code = that.Request.Query["auth_code"];
                if (string.IsNullOrWhiteSpace(auth_code))
                {
                    //两个问号的特殊处理
                    var meituan_callback = that.Request.Query["meituan_callback"].FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(meituan_callback) && meituan_callback.IndexOf("?auth_code=") >= 0)
                    {
                        auth_code = meituan_callback.Replace("?auth_code=", "");
                    }
                }
                if (string.IsNullOrWhiteSpace(auth_code))
                {
                    return msg;
                }

                var redirectUrl = HttpUtility.UrlEncode(GetMeituanCallbackUrl(mallID));

                var res = Mc.MeiTuan.APIClient.GetInstance.SessionAuthorization(new MeiTuan.ContractModel.SessionAuthorizationRequest()
                {
                    MallID = mallID,
                    AuthCode = auth_code,
                    RedirectUrl = redirectUrl
                });
                if (res.Code != 1)
                {
                    msg = res.Message;
                }
                else
                {
                    that.Response.Redirect("~/Weixin/WeixinEmpower/?mallID=" + mallID.ToString() + "&groupID=4");
                }
            }
            catch(Exception ex)
            {
                msg = ex.Message;
            }

            return msg;
        }

        private static string GetMeituanCallbackUrl(long mallID)
        {
            return $"{WebConfig.SiteDomain_Current}Weixin/WeixinEmpower/?mallID={mallID}&groupID=4&meituan_callback=";
        }
    }
}