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
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{

    public class CustomPrePhotoController : BaseController
    {
        
        public ActionResult Index(long mallID)
        {
            
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 公共素材库 - 瓶身index
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MaterialList)]
        public ActionResult IndexPub(long mallID)
        {

            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult GetActList(long mallID)
        {
            var result = CMSAPIClient._client.Get<Result<List<GetActListForSelectDto>>>(CMSAPIUrlConfig.Custom_ActListForSelect + "?mallid=" + MallID);
            return Json(result);
        }

        /// <summary>
        /// 获取酒标+酒标背景列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public JsonResult GetCustomPrePhoto(long mallID,long actID)
        {
            var dict = new Dictionary<string, string>() {
                {"mallID",mallID.ToString() },
                {"actID",actID.ToString() },
            };
            var result = CMSAPIClient._client.Get<Result<List<GetCustomPrePhotoDto>>>(CMSAPIUrlConfig.Custom_GetCustomPrePhoto, dict);
            return Json(result);
        }

        /// <summary>
        /// 公共素材库 - 获取酒标+徽标列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MaterialList)]
        public JsonResult GetCustomPrePhoto_Pub(PubPrePhotoGetListRequest request)
        {
            request.MallID = MallID;
             
            var result = CMSAPIClient._client.Post<PubPrePhotoGetListRequest, PageResult<List<GetCustomPrePhotoDto>>>(CMSAPIUrlConfig.Material_PubPrePhoto_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 保存合成图
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MaterialOperate)]
        public JsonResult SaveCustomPrePhoto(SaveCustomPrePhotoRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveCustomPrePhotoRequest, Result<List<GetCustomPrePhotoDto>>>(CMSAPIUrlConfig.Custom_SaveCustomPrePhoto, request);
            return Json(result);
        }
    }
}