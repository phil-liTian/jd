using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 三五好友组局活动Controller
    /// </summary>
    public class WineActivityController : BaseApiController
    {
        /// <summary>
        /// 获取酒局活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public PageResult<List<GetWineActModel>> GetPageList(GetWineActListRequest request)
        {
            return WineActivityBusiness.GetInstance.GetWineActList(request);
        }


        /// <summary>
        /// 获取酒局活动对应的参与人列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<List<WineActParticipantModel>> GetWinePartListByWa(GetWinePartListByWaRequest request)
        {
            return WineActivityBusiness.GetInstance.GetWinePartListByWa(request);
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<Result> ExportExcel(GetWineActListRequest request)
        {
            return await WineActivityBusiness.GetInstance.ExportExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }



        /// <summary>
        /// 获取对应酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<WineActConfigModel> GetWineActConfig(GetWineActConfigRequest request)
        {
            return WineActivityBusiness.GetInstance.GetWineActConfig(request);
        }

        /// <summary>
        /// 保存酒局配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<WineActConfigModel> SaveWineActConfig(SaveWineActConfigRequest request)
        {
            return WineActivityBusiness.GetInstance.SaveWineActConfig(request, CurrentCMSUser);
        }

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<WineActConfigModel> ResetWineActStore(ResetWineActStoreRequest request)
        {
            return WineActivityBusiness.GetInstance.ResetWineActStore(request, CurrentCMSUser);
        }
    }
}