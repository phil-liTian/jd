using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Preferential;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class PreferentialController : BaseController
    {
        private PreferentialService preferentialService;
        public PreferentialController(PreferentialService _preferentialService) {
            preferentialService = _preferentialService;
        }
        #region 优惠核心
        /// <summary>
        /// 获取首页配置数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>    
        [HttpPost]
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<BaseResponse<List<RightsSetParam>>> GetPreferentialList(GetRightsSetRequest request)
        {
            return await preferentialService.GetPreferentialList(request,WebConfig.SiteDomain_MP);
        }
        #region 设置
        /// <summary>
        /// 设置规则状态
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<BaseResponse> SetDiscountSet(SetDiscountSetRequest  request)
        {
            return await preferentialService.SetDiscountSet(request);

        }
        #endregion
        #endregion

        #region 券规则
        /// <summary>
        /// 券优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<BaseResponse<CouponPreferentialModel>> CouponDeduction(BaseMallIDRequest request)
        {
            return await preferentialService.CouponDeduction(request);
        }
        /// <summary>
        /// 获取优惠配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.PreferentialConfig)]
        public async Task<BaseResponse> EditCouponRightsSet(CouponPreferentialRequest request)
        {
            return await preferentialService.EditCouponRightsSet(request);
        }
        #endregion
    }
}
