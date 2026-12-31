using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 酒鬼酒私定二维码管理
    /// </summary>
    public class QRCodeController : BaseController
    {
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Edit(long mallId,long id=0)
        {
            ViewBag.Title = "编辑活动";
            ViewBag.MallID = mallId;
            ViewBag.Id = id;
            ViewBag.IsDetail = false;
            return View();
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Add(long mallId) {
            ViewBag.MallID = mallId;
            ViewBag.IsDetail = false;
            ViewBag.Title = "新增活动";
            return View("Edit");
        }

        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Detail(long mallId, long id) {
            ViewBag.Title = "查看活动";
            ViewBag.MallID = mallId;
            ViewBag.Id = id;
            ViewBag.IsDetail = true;
            return View("Edit");
        }

        /// <summary>
        /// 保存活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Save(SaveQRCodeActivityRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<SaveQRCodeActivityRequest, Result>(CMSAPIUrlConfig.QRCodeActivity_Save + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetList(QRCodeActivityRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<QRCodeActivityRequest, PageResult<List<GetQRCodeActivityDto>>>(CMSAPIUrlConfig.QRCodeActivity_PageList + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 活动上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Online(QRCodeUpdateRequest request) {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<QRCodeUpdateRequest, Result>(CMSAPIUrlConfig.QRCodeActivity_Online + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 活动下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Offline(QRCodeUpdateRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<QRCodeUpdateRequest, Result>(CMSAPIUrlConfig.QRCodeActivity_Offline + "?mallid=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 获取私定二维码活动信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult Get(long mallID, long actID) {
            Dictionary<string, string> param = new Dictionary<string, string>();
            param.Add("mallID", mallID.ToString());
            param.Add("actID", actID.ToString());
            var result = CMSAPIClient._client.Get<Result<GetQRActivityDto>>(CMSAPIUrlConfig.QRCodeActivity_Get + "?mallid=" + MallID, param);
            return Json(result);
        }

    }
}