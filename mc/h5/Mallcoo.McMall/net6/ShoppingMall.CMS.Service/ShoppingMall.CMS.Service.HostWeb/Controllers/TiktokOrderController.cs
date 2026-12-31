using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Tiktok;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Tiktok.Model;
using ShoppingMall.CMS.BusinessModel.Tiktok.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音订单
    /// </summary>
    public class TiktokOrderController : BaseApiController
    {


        /// <summary>
        /// 根据二维码查询券信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<Result<TiktokQueryOrderCouponModel>> QueryVerifyInfo(TiktokQueryOrderCouponRequest request)
        {
            return await TiktokOrderBusiness.GetInstance.QueryVerifyInfo(request, CurrentCMSUser);
        }

        /// <summary>
        /// 抖音码核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<Result<TiktokOrderVerifyModel>> Verify(TiktokOrderVerifyRequest request)
        {
            return await TiktokOrderBusiness.GetInstance.Verify(request, CurrentCMSUser);
        }

        /// <summary>
        /// 抖音码撤销核销信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<Result<TiktokOrderVerifyInfoModel>> QueryCancelVerifyInfo(TiktokOrderCancelVerifyRequest request)
        {
            return await TiktokOrderBusiness.GetInstance.QueryCancelVerifyInfo(request, CurrentCMSUser);
        }


        /// <summary>
        /// 抖音码撤销核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<Result> CancelVerify(TiktokOrderCancelVerifyRequest request)
        {
            return await TiktokOrderBusiness.GetInstance.CancelVerify(request, CurrentCMSUser);
        }
    }
}
