using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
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
    /// 主题配置相关
    /// </summary>
    public class CustomTitleController : BaseApiController
    {

        /// <summary>
        /// 获取主题配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public PageResult<List<GetCustomTitleModel>> GetPageList(GetCustomTitleRequest request)
        {
            if (request.PageIndex <= 0) { request.PageIndex = 1; }
            if (request.PageSize <= 0) { request.PageSize = 10; }
            return CustomTitleBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 保存主题配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result SaveCustomTitleConfig(SaveCustomTitleRequest request) {
            return CustomTitleBusiness.GetInstance.SaveCustomTitleConfig(request,CurrentCMSUser);
        }


        /// <summary>
        /// 获取主题详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleDetail)]
        public Result<GetTitleConfigModel> GetInfo(GetTitleConfigRequest request) {
            return CustomTitleBusiness.GetInstance.GetTitleInfo(request);
        }

        /// <summary>
        /// 上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result Online(GetTitleConfigRequest request) {
            return CustomTitleBusiness.GetInstance.UpdateConfigStatus(request, CustomTitleConfigStatus.OnLine, CurrentCMSUser);
        }

        /// <summary>
        /// 下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result Offline(GetTitleConfigRequest request) {
            return CustomTitleBusiness.GetInstance.UpdateConfigStatus(request, CustomTitleConfigStatus.OffLine, CurrentCMSUser);
        } 
        
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result Delete(GetTitleConfigRequest request) {
            return CustomTitleBusiness.GetInstance.Delete(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取模板酒标（徽标）配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result<List<GetLabelConfigModel>> GetLabelConfigs(GetLabelConfigRequest request)
        {
            return CustomTitleBusiness.GetInstance.GetLabelConfigs(request.MallID,request.TitleConfigID, CustomConfigType.WineLabel);
        }

        /// <summary>
        /// 获取模板酒标背景（酒标）配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result<List<GetLabelConfigModel>> GetLabelBackConfigs(GetLabelConfigRequest request)
        {
            return CustomTitleBusiness.GetInstance.GetLabelConfigs(request.MallID, request.TitleConfigID, CustomConfigType.WineLabelBack);
        }
    }
}
