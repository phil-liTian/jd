using Mc.Incentive.MP.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.MP.WebSite.Controllers
{
    public class ServiceController : Controller
    {
        /// <summary>
        /// 查询商场货商家数据
        /// </summary>
        private static MallOrShopService msSer = new MallOrShopService();

        /// <summary>
        /// 获取商家数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost, HttpGet]
        public async Task<JsonResult> GetShopList(long mallId)
        {
            var ShopList = await msSer.GetShopVerificationData(mallId);
            if(ShopList!=null && ShopList.Item1!=null && ShopList.Item2!=null && ShopList.Item3!=null && ShopList.Item4 != null)
            {
                return Json(new { success = true, data = ShopList.Item1, data2 = ShopList.Item2, data3 = ShopList.Item3, HaveCustCommercial = Convert.ToBoolean(ShopList.Item3) });
            }
            return Json(new { success = false, data = "无数据" });
        }
    }
}