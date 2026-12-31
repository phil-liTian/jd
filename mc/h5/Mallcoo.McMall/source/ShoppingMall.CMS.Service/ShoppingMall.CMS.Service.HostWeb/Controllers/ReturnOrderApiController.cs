using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 自提订单 自动退款操作
    /// </summary>
    public class ReturnOrderApiController : ApiController
    {
        /// <summary>
        /// 自动退款申请通过并 退款-确认收货
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isForce"></param>
        /// <returns></returns>
        //[HttpPost]
        //public Result ApproveAndDelivered(ApproveAndDeliveredRequest request)
        //{
        //    var result= ReturnOrderBusiness.GetInstance.Approve(request.id, request.isForce, new Mc.MPUserIdentity.ContractModel.CMSUserSModel {ID=0,Name="System" });
        //    if (result.Code == CodeEnum.Success)
        //    {
        //        return ReturnOrderBusiness.GetInstance.Delivered(request.id, new Mc.MPUserIdentity.ContractModel.CMSUserSModel { ID = 0, Name = "System" });
        //    }
        //    else {
        //        return result;
        //    }
        //}

    }
}
