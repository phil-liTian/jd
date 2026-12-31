
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class LabelController : BaseController
    {
        // GET: Label
        public ActionResult Product()
        {
            ViewBag.MallId = MallID;
            return View();
        }

        public ActionResult ProductView()
        {

            var result = CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetLabels + "?mallId=" + MallID);
            ViewBag.Models = result.Data;
            return View();
        }

        /// <summary>
        /// 获取素材库
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetSources()
        {
            var result = CMSAPIClient._client.Get<Result<List<PhotoDto>>>(CMSAPIUrlConfig.Label_GetSources + "?mallId=" + MallID);
            return Json(result);
        }

        /// <summary>
        /// 上传素材
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AddSource(AddSourceModel model)
        {
            var result = CMSAPIClient._client.Post<AddSourceModel, Result<PhotoDto>>(CMSAPIUrlConfig.Label_AddSource + "?mallId=" + MallID, model);

            return Json(result);
        }

        /// <summary>
        /// 删除素材
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DelSources(DelSourceModel model) {
            var result = CMSAPIClient._client.Post<DelSourceModel, Result>(CMSAPIUrlConfig.Label_DelSources + "?mallId=" + MallID, model);
            return Json(result);
        }

        /// <summary>
        /// 修改标签状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateLabelStatus(UpdateLabelStatusModel model)
        {
            model.MallID = MallID;
            var result = CMSAPIClient._client.Post<UpdateLabelStatusModel, Result>(CMSAPIUrlConfig.Label_UpdateLabelStatus + "?mallId=" + MallID, model);
            return Json(result);
        }


        /// <summary>
        /// 修改标签适用范围
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateLabelScope(UpdateLabelScopeRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdateLabelScopeRequest, Result>(CMSAPIUrlConfig.Label_UpdateLabelScope + "?mallId=" + MallID, request);
            return Json(result);
        }

        /// <summary>
        /// 新增或修改标签
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveLabel(AddOrUpdateModel m) {
            m.MallID = MallID;
            m.Type = Enum.LabelType.Product;
            var result = CMSAPIClient._client.Post<AddOrUpdateModel, Result>(CMSAPIUrlConfig.Label_AddOrUpdate + "?mallId=" + MallID, m);
            return Json(result);
        }

        /// <summary>
        /// 获取标签的下拉选择数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetLabelsForSelect(long mallId) {
            var result = CMSAPIClient._client.Get<Result<List<SelectModel>>>(CMSAPIUrlConfig.Label_GetLabelsForSelect + "?mallId=" + mallId);
            return Json(result);
        }

        /// <summary>
        /// 获取标签图标
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="labelId"></param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetLabelPhotos(long mallId,long labelId) {
            var result = CMSAPIClient._client.Get<Result<List<PhotoDto>>>(CMSAPIUrlConfig.Label_GetLabelPhotos + "?mallId=" + mallId + "&labelId=" +labelId) ;
            return Json(result);
        }

        #region 商品服务标签
        public ActionResult ProductService()
        {
            ViewBag.MallId = MallID;
            return View();
        }

        [HttpPost]
        public JsonResult GetList(long mallId) {
            return Json(CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Label_GetServiceLabels + "?mallId=" + mallId));
        }
        /// <summary>
        /// 新增或修改标签
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveServiceLabel(AddOrUpdateModel m)
        {
            m.MallID = MallID;
            m.Type = Enum.LabelType.Service_Product;
            var result = CMSAPIClient._client.Post<AddOrUpdateModel, Result>(CMSAPIUrlConfig.Label_AddOrUpdate + "?mallId=" + MallID, m);
            return Json(result);
        }
        #endregion

        #region 集团层


        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GroupProductService()
        {
            ViewBag.MallId = 0;
            return View("ProductService");
        }

        [HttpPost]
        [CheckGroup]
        [CheckPermissions(PermissionType.GroupBaseConfig, PermissionType.GroupProduct)]
        public JsonResult GetListForGroup()
        {
            return Json(CMSAPIClient._client.Get<Result<List<LabelModel>>>(CMSAPIUrlConfig.Group_Label_GetServiceLabels + "?groupId=" + GroupID));
        }
        /// <summary>
        /// 新增或修改标签
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public JsonResult SaveServiceLabelForGroup(AddOrUpdateModel m)
        {
            m.MallID = MallID;
            m.Type = Enum.LabelType.Service_Product;
            var result = CMSAPIClient._client.Post<AddOrUpdateModel, Result>(CMSAPIUrlConfig.Group_Label_AddOrUpdate + "?groupId=" + GroupID, m);
            return Json(result);
        }

        /// <summary>
        /// 修改标签适用范围
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public JsonResult UpdateLabelScopeForGroup(UpdateLabelScopeRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdateLabelScopeRequest, Result>(CMSAPIUrlConfig.Group_Label_UpdateLabelScope, request);
            return Json(result);
        }


        /// <summary>
        /// 修改标签状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public JsonResult UpdateLabelStatusForGroup(UpdateLabelStatusModel model)
        {
            model.MallID = 0;
            var result = CMSAPIClient._client.Post<UpdateLabelStatusModel, Result>(CMSAPIUrlConfig.Label_UpdateLabelStatus, model);
            return Json(result);
        }
        #endregion
    }
}