using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal;
using Mc.CardVoucher.MP.Service.Shop;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 商家券模板赠与商场Controller
    /// </summary>
    public class ShopBestowalController : BaseController
    {
        #region 商家券模板赠与商场列表（支持分页）
        /// <summary>
        /// 商家券模板赠与商场列表（支持分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result<List<BestowalRuleModel>>> BestowalRulePage(BestowalRulePageRequest request)
        {
            return await ShopBestowalService.GetInstance.BestowalRulePage(request);
        }
        #endregion

        #region 确认赠与（支持批量赠与）
        /// <summary>
        /// 确认赠与（支持批量赠与）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result<List<BestowalModel>>> Bestowal(BestowalRequest request)
        {
            return await ShopBestowalService.GetInstance.Bestowal(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }
        #endregion

        #region 修改赠与库存
        /// <summary>
        /// 修改赠与库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result> BestowalStoreUpdate(BestowalStoreUpdateRequest request)
        {
            return await ShopBestowalService.GetInstance.BestowalStoreUpdate(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }
        #endregion
    }
}