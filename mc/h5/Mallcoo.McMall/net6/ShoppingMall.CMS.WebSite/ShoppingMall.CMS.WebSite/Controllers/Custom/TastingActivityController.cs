using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 品鉴会活动Controller
    /// </summary>
    public class TastingActivityController : BaseController
    {
        /// <summary>
        /// 活动配置列表页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index(long mallId, string id = "")
        {
            ViewBag.MallID = mallId;
            ViewBag.TacID = id;
            return View();
        }

        /// <summary>
        /// 获取活动配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetTastingActConfigList(GetTastingActConfigListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetTastingActConfigListRequest, PageResult<List<TastingActConfigModel>>>(CMSAPIUrlConfig.TastingActivity_GetTastingActConfigList_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 活动参与列表页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ActivityIndex(long mallId, string tacID = "")
        {
            ViewBag.MallID = mallId;
            ViewBag.TacID = tacID;
            return View();
        }

        /// <summary>
        /// 获取活动参与记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetTastingActList(GetTastingActListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetTastingActListRequest, PageResult<List<GetTastingActModel>>>(CMSAPIUrlConfig.TastingActivity_GetTastingActList_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 获取参与人记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetTastingPartListByTa(GetTastingPartListByTaRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetTastingPartListByTaRequest, Result<List<TastingActParticipantModel>>>(CMSAPIUrlConfig.TastingActivity_GetTastingPartListByTa_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 导出 品鉴会活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<JsonResult> ExportConfigExcel(GetTastingActConfigListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetTastingActConfigListRequest, Result>(CMSAPIUrlConfig.TastingActivity_ExportConfigExcel_Url, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 导出 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<JsonResult> ExportTastingActListExcel(GetTastingActListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetTastingActListRequest, Result>(CMSAPIUrlConfig.TastingActivity_ExportTastingActListExcel_Url, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取对应酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetTastingActConfig(GetTastingActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetTastingActConfigRequest, Result<TastingActConfigModel>>(CMSAPIUrlConfig.TastingActivity_GetTastingActConfig_Url, request);
            if (result.Data != null)
            {
                result.Data.ActStartTime = Convert.ToDateTime(result.Data.ActStartTime).ToString("yyyy-MM-dd HH:mm:ss");
                result.Data.ActEndTime = Convert.ToDateTime(result.Data.ActEndTime).ToString("yyyy-MM-dd HH:mm:ss");
            }
            return Json(result);
        }



        /// <summary>
        /// 保存酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult SaveTastingActConfig(SaveTastingActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveTastingActConfigRequest, Result<TastingActConfigModel>>(CMSAPIUrlConfig.TastingActivity_SaveTastingActConfig_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 重置酒局库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult ResetTastingActStore(ResetTastingActStoreRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<ResetTastingActStoreRequest, Result<TastingActConfigModel>>(CMSAPIUrlConfig.TastingActivity_ResetTastingActStore_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult OnOffLine(TastingActOnOffLineRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<TastingActOnOffLineRequest, Result>(CMSAPIUrlConfig.TastingActivity_OnOffLine_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 新增活动前检查活动是否有重叠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult CheckConfigOverlap(SaveTastingActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveTastingActConfigRequest, Result<TastingActConfigModel>>(CMSAPIUrlConfig.TastingActivity_CheckConfigOverlap_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 导出台卡素材
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult ExportTableCard(TastingActExportTableCardRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<TastingActExportTableCardRequest, Result<string>>(CMSAPIUrlConfig.TastingActivity_ExportTableCard_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 下载指定url的文件
        /// </summary>
        /// <param name="url"></param>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task DownLoadFile(string url)
        {
            await DownLoadrHelper.DownloadFile(url);
        }
    }
}