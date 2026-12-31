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
    /// 素材库 - 公共寄语
    /// </summary>
    public class MaterialPubWishController : BaseController
    {
       
        [CheckPermission(PermissionType.MaterialList)]
        public ActionResult Index(long mallId,long labelBackId = 0,long titleId=0,long tempId=0,int type=1)
        {
            ViewBag.MallID = mallId;
            ViewBag.LabelBackId = labelBackId;
            ViewBag.TitleId = titleId;
            ViewBag.TempId = tempId;
            ViewBag.Type = type;
            return View();
        }


        /// <summary>
        /// 公共寄语列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public JsonResult GetPageList(PubWishGetListRequest request)
        {
            request.MallID = MallID;
            request.Type = Enum.Custom.WishesType.Common;
            if (request.LabelBackID > 0)
            {
                request.Type = Enum.Custom.WishesType.WineLabel;
            }
            if (request.TitleID > 0) {
                request.Type = Enum.Custom.WishesType.Title;
            }
            if (request.TemplateID > 0) {
                request.Type = Enum.Custom.WishesType.Template;
            }
            var result = CMSAPIClient._client.Post<PubWishGetListRequest, PageResult<List<PubWishesModel>>>(CMSAPIUrlConfig.Material_PubWish_GetList, request);
            return Json(result);
        }

        /// <summary>
        ///获取一条公共寄语
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult GetOne(MaterialBaseRequest request)
        {
            request.MallID = MallID;
            var result = CMSAPIClient._client.Post<MaterialBaseRequest, Result<PubWishesModel>>(CMSAPIUrlConfig.Material_PubWish_GetOne, request);
            if (result.Code != CodeEnum.Success)
            {
                throw new Exception(result.Message);
            }
            return Json(result);
        }

        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult DoEdit(PubWishSaveRequest request)
        {
            request.MallID = MallID;
            //request.Type = Enum.Custom.WishesType.Common;
            //if (request.LabelBackID > 0)
            //{
            //    request.Type = Enum.Custom.WishesType.WineLabel;
            //}
            var result = CMSAPIClient._client.Post<PubWishSaveRequest, Result>(CMSAPIUrlConfig.Material_PubWish_Save, request);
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
            var result = CMSAPIClient._client.Post<MaterialBaseRequest, Result>(CMSAPIUrlConfig.Material_PubWish_Del, new MaterialBaseRequest
            {
                MallID = mallID,
                ID = id
            });
            if (result.Code != CodeEnum.Success)
            {
                throw new Exception(result.Message);
            }
            return Json(result);
        }
    }
}