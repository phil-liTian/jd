using Mc.CatCoupon.MP.Service;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    /// <summary>
    /// 这边主要用作刷数据的一些方法，刷数据的方法慎用
    /// </summary>
    public class TestController : Controller
    {
        private CatMallMiniAppConfigService catMallMiniAppConfigService = new CatMallMiniAppConfigService();
        private CatSendCouponService catSendCouponService = new CatSendCouponService();



        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
        /// <summary>
        /// 更新配置数据
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> UpdateMallConfig()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var configList = await catMallMiniAppConfigService.GetAllMallAppConfig();
            foreach (var item in configList)
            {
                await catMallMiniAppConfigService.UpdateMallConfig(item);
            }
            return Json("Success");
        }

        /// <summary>
        /// 更新shopid
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> UpdateCatSendCoupon()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }

            int index = 0;
            while (true)
            {
                var list = await catSendCouponService.GetAllCatSendCoupon(index);
                if (list.Count == 0)
                {
                    break;
                }
                foreach (var item in list)
                {
                    await catSendCouponService.UpdateCatSendCoupon(item);
                }
                index = index + 1000;
            }
            return Json("success");

        }
    }
}