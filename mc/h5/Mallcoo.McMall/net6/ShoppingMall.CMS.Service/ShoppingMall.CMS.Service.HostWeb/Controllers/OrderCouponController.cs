using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Coupon;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.OrderCouon;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单券相关
    /// </summary>
    public class OrderCouponController : BaseApiController
    {

        /// <summary>
        /// 抖音券明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DouYinCodeVerifyRecord)]
        public async Task<PageResult<List<GetCouponListModel>>> GetList(GetCouponListRequest request)
        {
            return await OrderCouponBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 抖音券明细列表 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DouYinCodeVerifyRecord)]
        public async Task<Result> Export(GetCouponListRequest request)
        {
            return await OrderCouponBusiness.GetInstance.Export(request,CurrentCMSUser, WebConfig.Search_Minute);
        }
    }
}
