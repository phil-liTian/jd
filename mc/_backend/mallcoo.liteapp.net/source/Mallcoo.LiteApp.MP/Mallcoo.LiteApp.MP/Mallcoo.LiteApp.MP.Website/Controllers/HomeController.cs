using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Error()
        {
            return View();
        }

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        [HttpGet]
        public async Task<JsonResult> ReBuildApps()
        {
            WxMiniAppService wxMiniAppService = new WxMiniAppService();
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 1000);
            foreach (var item in apps.Data)
            {
                item.VersionType = Enum.VersionType.Custom;
                item.ReleaseType = Enum.ReleaseType.Product;
                if (string.IsNullOrEmpty(item.Version))
                {
                    if (Regex.IsMatch(item.Version, @"^\d+(\.\d+)+$"))
                    {
                        item.VersionType = Enum.VersionType.Standard;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(item.CurrentVersion) && Regex.IsMatch(item.CurrentVersion, @"^\d+(\.\d+)+$"))
                    {
                        item.VersionType = Enum.VersionType.Standard;
                    }
                }
                await wxMiniAppService.UpdateMiniApp(item, "");
            }

            return Json("ok");
        }

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public async Task<JsonResult> ReBuildAppsUserNameOne()
        {
            WxMiniAppService wxMiniAppService = new WxMiniAppService();
            //var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 0, 1000);
            //foreach (var item in apps.Data)
            //{
            try
            {
                await Mc.OPService.Client.APIClient.GetInstance.RelashMiniAuthorizerInfoAsync(new Mc.OPService.ContractModel.WxMini.RelashMiniAuthorizerInfoRequest()
                {
                    MallID = 10845,
                    AppID = "wx2c764c346c175a99"
                });
            }
            catch (Exception) { }
            //}
            return Json("ok");
        }

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public async Task<JsonResult> ReBuildAppsUserName(int index)
        {
            WxMiniAppService wxMiniAppService = new WxMiniAppService();
            var apps = await wxMiniAppService.GetWxMiniApps(new Entity.WxMiniApp(), 100, index);
            int count = 0;
            foreach (var item in apps.Data)
            {
                try
                {
                    await Mc.OPService.Client.APIClient.GetInstance.RelashMiniAuthorizerInfoAsync(new Mc.OPService.ContractModel.WxMini.RelashMiniAuthorizerInfoRequest()
                    {
                        MallID = item.MallID,
                        AppID = item.AppID
                    });
                    count++;
                }
                catch (Exception) { }
            }
            return Json("ok:" + count.ToString());
        }
    }
}