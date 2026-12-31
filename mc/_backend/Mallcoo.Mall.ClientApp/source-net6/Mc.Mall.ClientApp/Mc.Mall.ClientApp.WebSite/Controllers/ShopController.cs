using Mc.ClientUser.Auth.CacheClient;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopController : BaseController
    {
        #region 列表
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            ViewBag.IsUseBlockMap = false;
            GetMallConfigRequest request = new GetMallConfigRequest();
            request.MallID = MallID;
            var res = Util.MallAPIClient.GetInstance.GetMallConfig(request);
            if (res != null && res.Code == 1 && res.Data != null)
            {
                ViewBag.IsUseBlockMap = res.Data.IsUseBlockMap;
            }
            return View();
        }

        /// <summary>
        /// 收藏列表
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult FavouriteList()
        {
            return View();
        }
        #endregion

        #region 详情
        /// <summary>
        /// 详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Detail(long id = 0)
        {
            ViewBag.NowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ViewBag.UID = await GetUID(); 
            //商户类型判断，如果是影院，则走其单独处理
            var getShopRequest = new Service.ContractModel.GetShopRequest()
            {
                ID = id,
                MallID = MallID
            };
            //剥离对影院的依赖，不再做影院特殊处理
            return View();
        }
        #endregion

    }
}