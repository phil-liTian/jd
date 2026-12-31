using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 线下支付配置
    /// </summary>
    public class PayConfigController : BaseApiController
    {
        /// <summary>
        /// 获取线下支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<PayConfig> GetConfig(long mallId) {
            return PayConfigBusiness.GetInstance.GetConfig(mallId);
        }


        /// <summary>
        /// 保存线下支付配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Save(SavePayConfigRequest request) {
            return PayConfigBusiness.GetInstance.SaveConfig(request,CurrentCMSUser);
        }


        /// <summary>
        /// 线下打款确认收款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result ConfirmRemit(ConfirmRemitRequest request) {
            return PayConfigBusiness.GetInstance.ConfirmRemit(request, CurrentCMSUser);
        }
    }
}
