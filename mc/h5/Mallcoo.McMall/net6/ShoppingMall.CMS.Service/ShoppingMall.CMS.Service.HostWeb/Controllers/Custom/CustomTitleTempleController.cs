using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 主题模板
    /// </summary>
    public class CustomTitleTempleController : BaseApiController
    {
        /// <summary>
        /// 获取主题模板配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleList)]
        public PageResult<List<GetTitleTempleListModel>> GetPageList(GetTitleTempleListRequest request)
        {
            if (request.PageIndex <= 0) { request.PageIndex = 1; }
            if (request.PageSize <= 0) { request.PageSize = 10; }
            return CustomTitleTempleBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 保存模板数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public async Task<Result> SaveData(SaveTitleTempleRequest request) {
            var baseUrl = WebConfig.Client_Base_Url;
            return await CustomTitleTempleBusiness.GetInstance.SaveData(request, baseUrl, CurrentCMSUser);
        }

        /// <summary>
        /// 模板删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result Delete(GetTitleTempleRequest request) {
            return CustomTitleTempleBusiness.GetInstance.Delete(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TitleOperate)]
        public Result<GetTitleTempleModel> GetInfo(GetTitleTempleRequest request) {
            return CustomTitleTempleBusiness.GetInstance.GetInfo(request);
        }

        /// <summary>
        /// 上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        [HttpPost]
        public Result Online(GetTitleTempleRequest request) {
            return CustomTitleTempleBusiness.GetInstance.UpdateStatus(request, CustomTitleConfigStatus.OnLine,CurrentCMSUser);
        }

        /// <summary>
        /// 下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TitleOperate)]
        [HttpPost]
        public Result Offline(GetTitleTempleRequest request) {
            return CustomTitleTempleBusiness.GetInstance.UpdateStatus(request, CustomTitleConfigStatus.OffLine, CurrentCMSUser);
        }
            
    }
}
