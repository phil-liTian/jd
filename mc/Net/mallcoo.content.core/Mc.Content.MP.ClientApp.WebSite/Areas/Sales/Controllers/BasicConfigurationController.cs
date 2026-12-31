using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.Entity;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
    public class BasicConfigurationController : BaseController
    {
        #region 实例化
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }
        #endregion

        [CheckPermission(PermissionList.BasicConfiguration)]
        public async Task<ActionResult> List(long mallID)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            ViewBag.IsSaleDataNeedApprove = mallConfig != null ? mallConfig.IsSaleDataNeedApprove : false;
            ViewBag.IsSaleDataNeedPhoto = mallConfig != null ? mallConfig.IsSaleDataNeedPhoto : false;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;
            ViewBag.IsBusinessHours = mallConfig != null ? mallConfig.IsBusinessHours : false;

            return View();
        }

        /// <summary>
        /// 其他设置项
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> SaveOtherConfig(long mallID, bool isSaleDataNeedApprove, bool isSaleDataNeedPhoto, bool isSalesShopGroup, bool isBusinessHours)
        {
            try
            {
                await mallConfigRepo.UpdateAsyncSales(mallID, isSaleDataNeedApprove, isSaleDataNeedPhoto, isSalesShopGroup, isBusinessHours);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
    }
}