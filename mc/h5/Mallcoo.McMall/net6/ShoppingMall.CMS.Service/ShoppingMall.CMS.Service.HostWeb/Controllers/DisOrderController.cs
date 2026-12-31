using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销 订单明细
    /// </summary>
    public class DisOrderController : BaseApiController
    {
        /// <summary>
        /// 分销订单明细列表
        /// </summary>
        [CheckPermission(PermissionType.DistributionOrderList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DOrderListResponse> GetDOrderList(DOrderListRequest request)
        {
            return DistributionBusiness.GetInstance.GetDOrderList(request, this.CurrentCMSUser, isExport: false);
        }

        /// <summary>
        /// 佣金发放失败后重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionOrderList)]
        [HttpPost]
        [HttpGet]
        [CheckUltraVires]
        public Result ReleaseRetry(long dTradeID, long mallId)
        {
            return DistributionBusiness.GetInstance.ReleaseRetry(dTradeID, mallId, this.ToUser());
        }

        /// <summary>
        /// 获取分销订单明细
        /// </summary>
        [CheckPermission(PermissionType.DistributionOrderList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DOrderDetailListResponse> GetDOrderDetail(DOrderDetailListRequest request)
        {
            return DistributionBusiness.GetInstance.GetDOrderDetail(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 分销订单数据导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionExport)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> DisOrderExport(DOrderListRequest request)
        {
            return await DistributionBusiness.GetInstance.DisOrderExport(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
    }
}