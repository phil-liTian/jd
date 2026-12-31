using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class PointController : BaseController
    {
        public ActionResult Wxqr(string ps, string mc, string fn)
        {
            return RedirectToAction("Index", new { FN = fn, ct = "goago" });
        }

        public ActionResult Xhqr(string id,string t)
        {
            return RedirectToAction("Index", new { FN = id + "_" + t, ct = "hy" });
        }

        [ThirdPlatformAuth(IsNeedToken = true)]
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> QR(string url)
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                return Json(new { m = 0, e = "url参数为空" }, JsonRequestBehavior.AllowGet);
            }

            var mobile = string.Empty;
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = MallID, UID = await GetUID() });

            Dictionary<string, string> para = new Dictionary<string, string>();

            para.Add("identity_type", "1");
            para.Add("identity", userRes?.Data?.Mobile);
            para.Add("success_notify_url", "/qrc/score/success");
            para.Add("fail_notify_url", "/qrc/score/fail");
            para.Add("timestamp", Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString());
            para.Add("signature", Mc.Web.Util.EncryptHelper.MD5EncryptTo32(string.Join("", para.Values) + "Wit0_RQ9aDlja-_-yMbKL__LGUfX"));

            return Redirect(Mc.Web.Util.Common.AddUrlParams(url, para));
        }

        /// <summary>
        /// 武汉群光
        /// </summary>
        /// <returns></returns>
        [ThirdPlatformAuth(IsNeedToken = true)]
        public async Task<ActionResult> List()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}

            return View();
        }

        /// <summary>
        /// 有清零积分的积分查询
        /// </summary>
        /// <returns></returns>
        [ThirdPlatformAuth(IsNeedToken = true)]
        public async Task<ActionResult> PointList()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        /// <summary>
        /// 跳转标准版扫码积分
        /// </summary>
        /// <returns></returns>
        public ActionResult SQR()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [ThirdPlatformAuth(IsNeedToken = true)]
        public async Task<ActionResult> pointListNew()
        {
            return View();
        }

        [ThirdPlatformAuth(IsNeedToken = true)]
        public ActionResult Integral()
        {
            return View();
        }

        [ThirdPlatformAuth(IsNeedToken = true)]
        public ActionResult PosPoint()
        {
            return View();
        }
    }
}