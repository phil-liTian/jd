using ShoppingMall.CMS.Business.BatchCustom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    public class BCReturnOrderController : BaseApiController
    {

        /// <summary>
        /// 退单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderList)]
        public PageResult<List<GetBCReturnOrderListDto>> GetPageList(GetBCustomReturnOrderRequest request)
        {
            return BatchCustomReturnOrderBusiness.GetInstance.GetPageList(request);
        }


        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public Result Approve(BCustomReturnOrderRequest request)
        {
            return BatchCustomReturnOrderBusiness.GetInstance.Approve(request, CurrentCMSUser);
        }

        /// <summary>
        /// 审核驳回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public Result Reject(BCustomReturnOrderRejectRequest request)
        {
            return BatchCustomReturnOrderBusiness.GetInstance.Reject(request, CurrentCMSUser);
        }

        /// <summary>
        /// 确认打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public Result Delivered(BCustomReturnOrderRequest request)
        {
            return BatchCustomReturnOrderBusiness.GetInstance.Delivered(request, CurrentCMSUser);
        }


    }
}
