using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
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
    /// 员工分享官开单作业活动
    /// </summary>
    public class StaffLaXinActivityController : BaseApiController
    {
        /// <summary>
        /// 活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<Page<StaffLaXinActivityModel>> GetPageList(StaffLaXinActListRequest request)
        {
            return StaffLaXinActivityBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<StaffLaXinActItemModel>> GetItemList(StaffLaXinActItemListRequest request)
        {
            return StaffLaXinActivityBusiness.GetInstance.GetItemList(request);
        }

        /// <summary>
        /// 获取活动配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<StaffLaXinActConfigModel> GetInfo(long mallId)
        {
            return StaffLaXinActivityBusiness.GetInstance.GetInfo(mallId);
        }

        /// <summary>
        /// 保存员工开单作业活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result SaveConfig(StaffLaXinActConfigRequest request)
        {
            return StaffLaXinActivityBusiness.GetInstance.SaveConfig(request, CurrentCMSUser.ID, CurrentCMSUser.NickName);
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<Result> ExportExcel(StaffLaXinActListRequest request)
        {
            return await StaffLaXinActivityBusiness.GetInstance.ExportExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<StaffLaXinActConfigModel> ResetActStore(ResetWineActStoreRequest request)
        {
            return StaffLaXinActivityBusiness.GetInstance.ResetWineActStore(request, CurrentCMSUser);
        }
    }
}
