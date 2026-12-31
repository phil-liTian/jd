using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酒瓶、酒标与酒标背景合成缩略图
    /// </summary>
    public class CustomPrePhotoController : BaseApiController
    {
        /// <summary>
        /// 获取定制活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MaterialList)]
        [HttpGet]
        [HttpPost]
        public Result<List<GetActListForSelectDto>> GetActListForSelect(long mallID)
        {
            return CustomActivityBusiness.GetInstance.GetActListForSelect(mallID);
        }

        /// <summary>
        ///  获取酒瓶、酒标与酒标背景合成缩略图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpGet]
        [HttpPost]
        public Result<List<GetCustomPrePhotoDto>> GetCustomPrePhoto(long mallID, long actID)
        {
            return CustomPrePhotoBusiness.GetInstance.GetCustomPrePhoto(mallID, actID);
        }

        /// <summary>
        /// 保存酒瓶、酒标与酒标背景合成缩略图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MaterialOperate)]
        [HttpGet]
        [HttpPost]
        public Result SaveCustomPrePhoto(SaveCustomPrePhotoRequest request)
        {
            return CustomPrePhotoBusiness.GetInstance.SaveCustomPrePhoto(request, CurrentCMSUser);
        }
    }
}
