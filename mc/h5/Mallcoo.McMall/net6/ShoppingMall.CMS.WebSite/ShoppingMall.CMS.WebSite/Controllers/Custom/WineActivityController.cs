using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 三五好友组局活动记录
    /// </summary>
    public class WineActivityController : BaseController
    {
        /// <summary>
        /// 酒局活动列表页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 获取记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetPageList(GetWineActListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineActListRequest, PageResult<List<GetWineActModel>>>(CMSAPIUrlConfig.WineActivity_GetPageList_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 获取参与人记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetWinePartListByWa(GetWinePartListByWaRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWinePartListByWaRequest, Result<List<WineActParticipantModel>>>(CMSAPIUrlConfig.WineActivity_GetWinePartListByWa_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 导出 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<JsonResult> ExportExcel(GetWineActListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetWineActListRequest, Result>(CMSAPIUrlConfig.WineActivity_ExportExcel_Url, request);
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
        public JsonResult GetWineActConfig(GetWineActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineActConfigRequest, Result<WineActConfigModel>>(CMSAPIUrlConfig.WineActivity_GetWineActConfig_Url, request);
            if(result.Data != null)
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
        public JsonResult SaveWineActConfig(SaveWineActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveWineActConfigRequest, Result<WineActConfigModel>>(CMSAPIUrlConfig.WineActivity_SaveWineActConfig_Url, request);
            return Json(result);
        }


        /// <summary>
        /// 重置酒局库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult ResetWineActStore(ResetWineActStoreRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<ResetWineActStoreRequest, Result<WineActConfigModel>>(CMSAPIUrlConfig.WineActivity_ResetWineActStore_Url, request);
            return Json(result);
        }
    }
}