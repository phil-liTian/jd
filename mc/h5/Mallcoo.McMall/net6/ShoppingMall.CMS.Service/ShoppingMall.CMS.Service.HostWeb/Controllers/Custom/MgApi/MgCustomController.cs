using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom.MgApi
{
    /// <summary>
    /// 猫管家 - 定制单相关
    /// </summary>
    public class MgCustomController : BaseApiController
    {

        /// <summary>
        /// 猫管家- 定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<CustomOrderListResponse> GetCustomOrderList(CustomOrderListRequest request)
        {
            return CustomMgBusiness.GetInstance.GetCustomOrderList(request);
        }

        /// <summary>
        /// 猫管家- 开始拣货
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result StartPickUp(CustomOrderPickupRequest request)
        {
            return CustomMgBusiness.GetInstance.StartPickUp(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 猫管家- 完成拣货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result FinishPickUp(CustomOrderPickupRequest request)
        {
            return CustomMgBusiness.GetInstance.FinishPickUp(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 猫管家- 商品定制 - (酒标、寄语) - 已完成
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result FinishSingleCustom(FinishCustomRequest request)
        {
            return CustomMgBusiness.GetInstance.FinishSingleCustom(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 猫管家- 完成定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result FinishAllCustom(FinishAllCustomRequest request)
        {
            return CustomMgBusiness.GetInstance.FinishAllCustom(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 猫管家-开始寄存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result StartDeposit(StatrDepositRequest request)
        {
            return CustomMgBusiness.GetInstance.StartDeposit(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 猫管家-发货接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result COrderSend(GetSendDetailRequest request)
        {
            return CustomMgBusiness.GetInstance.COrderSend(request, this.CurrentCMSUser);
        }
    }
}
