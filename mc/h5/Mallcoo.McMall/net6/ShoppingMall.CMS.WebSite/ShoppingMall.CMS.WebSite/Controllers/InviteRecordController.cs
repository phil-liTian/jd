using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 邀请好友开卡记录
    /// </summary>
    public class InviteRecordController : BaseController
    {
        [CheckPermission(PermissionType.InviteRecord)]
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
        [CheckPermission(PermissionType.InviteRecord)]
        public JsonResult GetList(GetInviteListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetInviteListRequest, Result<PageResult<List<GetInviteListModel>>>>(CMSAPIUrlConfig.InviteRecord_GetList + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        public JsonResult GetDetail(GetInviteDetailsRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetInviteDetailsRequest, Result<List<GetInviteDetailsModel>>>(CMSAPIUrlConfig.InviteRecord_Detail, request);
            return Json(result);
        }

        /// <summary>
        /// 获取保存分享配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        public JsonResult SaveShareConfig(ShareConfig request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<ShareConfig, Result>(CMSAPIUrlConfig.ShareConfig_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 获取分享配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        public JsonResult GetShareConfig()
        {
            string url = string.Format(CMSAPIUrlConfig.ShareConfig_Get, MallID);
            var result = CMSAPIClient._client.Get<Result<ShareConfig>>(url);
            return Json(result);
        }

        /// <summary>
        /// 导出 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        public async Task<JsonResult> Export(GetInviteListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetInviteListRequest, Result>(CMSAPIUrlConfig.InviteRecord_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}