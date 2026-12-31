using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 寄存方式配置
    /// </summary>
    public class DepositConfigController : BaseApiController
    {
        /// <summary>
        /// 获取寄存配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetDepositConfigListResponse> GetList(GetDepositConfigListRequest request)
        {
            return DepositConfigBusiness.GetInstance.DepositConfigGetList(request);
        }


        /// <summary>
        /// 获取单个寄存配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<DepositConfigDto> GetOne(GetDepositConfigRequest request)
        {
            return DepositConfigBusiness.GetInstance.DepositConfigGetOne(request);
        }

        /// <summary>
        /// 保存寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Save(SaveDepositConfigRequest request) {
            return DepositConfigBusiness.GetInstance.DepositConfigSave(request, CurrentCMSUser);
        }

        /// <summary>
        /// 设置为厂长推荐
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Recommend(DepositRecommendRequest request) {
            return DepositConfigBusiness.GetInstance.Recommend(request, CurrentCMSUser,true);
        }

        /// <summary>
        /// 取消厂长推荐
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result CancelRecommend(DepositRecommendRequest request)
        {
            return DepositConfigBusiness.GetInstance.Recommend(request, CurrentCMSUser, false);
        }

        /// <summary>
        /// 保存快递方式
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expressWay"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result SaveExpressWay([FromQuery]long id, [FromQuery]ExpressWayEnum expressWay) {
            return DepositConfigBusiness.GetInstance.SaveExpressWay(id, expressWay);
        }
    }
}
