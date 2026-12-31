using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Core;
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
    /// 品鉴会活动Controller
    /// </summary>
    public class TastingActivityController : BaseApiController
    {
        /// <summary>
        /// 获取活动配置列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public PageResult<List<TastingActConfigModel>> GetTastingActConfigList(GetTastingActConfigListRequest request)
        {
            return TastingActivityBusiness.GetInstance.GetTastingActConfigList(request);
        }

        /// <summary>
        /// 获取酒局活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public PageResult<List<GetTastingActModel>> GetTastingActList(GetTastingActListRequest request)
        {
            return TastingActivityBusiness.GetInstance.GetTastingActList(request);
        }


        /// <summary>
        /// 获取酒局活动对应的参与人列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<List<WineActParticipantModel>> GetTastingPartListByTa(GetTastingPartListByTaRequest request)
        {
            return TastingActivityBusiness.GetInstance.GetTastingPartListByTa(request);
        }

        /// <summary>
        /// 导出品鉴会活动Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<Result> ExportConfigExcel(GetTastingActConfigListRequest request)
        {
            return await TastingActivityBusiness.GetInstance.ExportConfigExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 导出用户参与记录Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<Result> ExportTastingActListExcel(GetTastingActListRequest request)
        {
            return await TastingActivityBusiness.GetInstance.ExportTastingActListExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }



        /// <summary>
        /// 获取对应酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<TastingActConfigModel> GetTastingActConfig(GetTastingActConfigRequest request)
        {
            return TastingActivityBusiness.GetInstance.GetTastingActConfig(request);
        }

        /// <summary>
        /// 保存酒局配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public async Task<Result<TastingActConfigModel>> SaveTastingActConfig(SaveTastingActConfigRequest request)
        {
            return await TastingActivityBusiness.GetInstance.SaveTastingActConfig(request, CurrentCMSUser);
        }

        ///// <summary>
        ///// 重置库存
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.JiuCustom)]
        //[HttpPost]
        //public Result<TastingActConfigModel> ResetTastingActStore(ResetTastingActStoreRequest request)
        //{
        //    return TastingActivityBusiness.GetInstance.ResetTastingActStore(request, CurrentCMSUser);
        //}

        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result OnOffLine(TastingActOnOffLineRequest request)
        {
            return TastingActivityBusiness.GetInstance.OnOffLine(request, CurrentCMSUser);
        }

        /// <summary>
        /// 新增活动前检查活动是否有重叠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<TastingActConfigModel> CheckConfigOverlap(SaveTastingActConfigRequest request)
        {
            return TastingActivityBusiness.GetInstance.CheckConfigOverlap(request);
        }


        /// <summary>
        /// 导出台卡素材
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result<string> ExportTableCard(TastingActExportTableCardRequest request)
        {
            return TastingActivityBusiness.GetInstance.ExportTableCard(request, WebConfig.SDP_MiniAppID, WebConfig.SDP_TastingAct_MiniAppUrl_Tamp
                , WebConfig.UploadUrl, WebConfig.UploadBaseKey, CurrentCMSUser);
        }
    }
}