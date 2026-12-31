using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销员
    /// </summary>
    public class DistributerController : BaseApiController
    {
        /// <summary>
        /// 分销员列表
        /// </summary>
        [CheckPermission(PermissionType.DistributerList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DistributerListResponse> GetDistributerList(DistributerListRequest request)
        {
            return DistributionBusiness.GetInstance.GetDistributerList(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 分销员数据导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributerList)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> DistributerExport(DistributerListRequest request)
        {
            return await DistributionBusiness.GetInstance.DistributerExport(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 分销参与用户列表
        /// </summary>
        [CheckPermission(PermissionType.DistributerList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DisCustomerResponse> GetDisCustomerList(DisCustomerRequest request)
        {
            return DistributionBusiness.GetInstance.GetDisCustomerList(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 分销参与用户导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributerList)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> DisCustomerExport(DisCustomerRequest request)
        {
            return await DistributionBusiness.GetInstance.DisCustomerExport(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributerList)]
        [CheckUltraVires]
        public Result Unbind(DistributerUnbindRequest request)
        {
            return DistributionBusiness.GetInstance.Unbind(request, this.ToUser());
        }
    }
}