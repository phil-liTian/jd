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
    /// 品鉴会申请Controller
    /// </summary>
    public class WineTasteActivityController : BaseController
    {
        /// <summary>
        /// 品鉴会申请列表页面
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
        /// 获取活动配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetWineTasteActList(GetWineTasteActListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineTasteActListRequest, PageResult<List<GetWineTasteActModel>>>(CMSAPIUrlConfig.WineTasteActivity_GetWineTasteActList_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 导出 品鉴会申请单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<JsonResult> ExportExcel(GetWineTasteActListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetWineTasteActListRequest, Result>(CMSAPIUrlConfig.WineTasteActivity_ExportExcel_Url, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 创建品鉴会三五好友活动成功后记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult SaveAddConfigSuccess(SaveAddConfigSuccessRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveAddConfigSuccessRequest, Result>(CMSAPIUrlConfig.WineTasteActivity_SaveAddConfigSuccess_Url, request);
            return Json(result);
        }
    }
}