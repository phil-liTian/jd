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
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 敬酒送祝福活动记录
    /// </summary>
    public class WineBlessActivityController : BaseController
    {
        /// <summary>
        /// 敬酒送祝福活动列表页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BlessActList)]
        public ActionResult Index(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 获取祝福记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActList)]
        public JsonResult GetPageList(GetWineBlessActListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineBlessActListRequest, PageResult<List<GetWineBlessActModel>>>(CMSAPIUrlConfig.WineBlessActivity_GetPageList_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 获取祝福详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActList)]
        public JsonResult GetDetailPageList(GetWineBlessDetailRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineBlessDetailRequest, PageResult<List<WineBlessDetailModel>>>(CMSAPIUrlConfig.WineBlessActivity_GetDetailPageList_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 获取祝福详情得券数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActList)]
        public JsonResult GetWineBlessCouponDetail(GetWineBlessCouponDetailRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineBlessCouponDetailRequest, Result<WineBlessCouponDetail>>(CMSAPIUrlConfig.WineBlessActivity_GetWineBlessCouponDetail_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 获取下一期的活动期数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActList)]
        public JsonResult GetNextActConfigRoundNo(GetActConfigRoundNoRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetActConfigRoundNoRequest, Result<string>>(CMSAPIUrlConfig.WineBlessActivity_GetNextActConfigRoundNo_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 保存活动期数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActList)]
        public JsonResult UpdateActConfig(UpdateActConfigRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<UpdateActConfigRequest, Result<WineBlessActConfigModel>>(CMSAPIUrlConfig.WineBlessActivity_UpdateActConfig_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 获取送祝福活动配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BLessActSetting)]
        public JsonResult GetActConfigList(GetWineBlessActConfigListRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<GetWineBlessActConfigListRequest, Result<List<WineBlessActConfigModel>>>(CMSAPIUrlConfig.WineBlessActivity_GetActConfigList_Url, request);
            return Json(result);
        }

        /// <summary>
        /// 导出 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActListExport)]
        public async Task<JsonResult> ExportExcel(GetWineBlessActListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetWineBlessActListRequest, Result>(CMSAPIUrlConfig.WineBlessActivity_ExportExcel_Url, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}