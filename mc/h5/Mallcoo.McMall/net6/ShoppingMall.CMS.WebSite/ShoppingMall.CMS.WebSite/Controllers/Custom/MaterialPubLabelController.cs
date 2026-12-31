using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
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
    /// 素材库 - 公共徽标
    /// </summary>
    public class MaterialPubLabelController : BaseController
    {
       
        [CheckPermission(PermissionType.MaterialList)]
        public ActionResult Index(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 公共徽标列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public JsonResult GetPageList(PubLabelGetListRequest request)
        {
            request.MallID = MallID;
            request.Type = Enum.Custom.CustomConfigType.WineLabel;
            var result = CMSAPIClient._client.Post<PubLabelGetListRequest, PageResult<List<PubLabelModel>>>(CMSAPIUrlConfig.Material_PubLabel_GetList, request);
            return Json(result);
        }

        /// <summary>
        ///获取一条公共徽标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult GetOne(MaterialBaseRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<MaterialBaseRequest, Result<PubLabelModel>>(CMSAPIUrlConfig.Material_PubLabel_GetOne, request);
            if (result.Code != CodeEnum.Success)
            {
                throw new Exception(result.Message);
            }
            return Json(result);
        }

        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult DoEdit(PubLabelSaveRequest request)
        {
            request.MallID = MallID;
            request.Type = Enum.Custom.CustomConfigType.WineLabel;
            var result = CMSAPIClient._client.Post<PubLabelSaveRequest, Result>(CMSAPIUrlConfig.Material_PubLabel_Save, request);
            if (result.Code != CodeEnum.Success)
            {
                throw new Exception(result.Message);
            }
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult DoDelete(long mallID, int id)
        {
            var result = CMSAPIClient._client.Post<MaterialBaseRequest, Result>(CMSAPIUrlConfig.Material_PubLabel_Del, new MaterialBaseRequest
            {
                MallID = mallID,
                ID = id
            });
            return Json(result);
        }
    }
}