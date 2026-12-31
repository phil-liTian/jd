using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Config;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 券配置controller
    /// </summary>
    public class ConfigController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 券配置service
        /// </summary>
        private static CouponConfigService configService => new CouponConfigService();
        #endregion

        #region 商户券模板审核配置页
        /// <summary>
        /// 商户券模板审核配置页
        /// </summary>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Config_ShopRuleAudit)]
        public ActionResult ShopConfig()
        {
            return View();
        }
        #endregion

        /// <summary>
        /// 获取商场对应的券配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Config_ShopRuleAudit)]
        [HttpPost]
        public async Task<JsonResult> GetConfig(long mallID)
        {
            MPResponse<CouponConfig> response = new MPResponse<CouponConfig>() { Code = Enum.Code.Success };
            response.Data = await configService.GetByMallID(mallID);

            return Json(response);
        }

        /// <summary>
        /// 保存商户券配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Config_ShopRuleAudit)]
        [HttpPost]
        public async Task<JsonResult> SaveShopConfig(SaveShopConfigRequest request)
        {
            MPResponse response = await configService.UpdateShopRuleConfig(request);
            return Json(response);
        }
    }
}