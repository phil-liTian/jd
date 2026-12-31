using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.MPVerification;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    public class CouponVerfController : BaseController
    {
        #region 初始化


        private CouponVerfService mpvService = new CouponVerfService();

        #endregion

        #region 券核销分页查询接口

        /// <summary>
        /// 后台发券模板分页查询接口
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CardVoucherVerification)]
        [HttpPost]
        public async Task<MPResponse<List<CouponVerfPageListViewModel>>> GetCouponVerfPageList(VoucherDetailsListView param)
        {
            var result = await mpvService.GetByCouponVerfPageList(param, Identity.CMSUser);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");

            return result;
        }

        #endregion
    }
}