using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 首页滚动
    /// </summary>
    public class FocusPhotosController : BaseApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.ProductList, PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result Search(FocusPhotosSearch search)
        {
            return FocusPhotosBusiness.GetInstance.Search(search);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.FocusPhotosEdit)]
        [CheckUltraVires]
        public Result GetByID([FromRouteAndQuery] long id, [FromRouteAndQuery] long mallId)
        {
            return FocusPhotosBusiness.GetInstance.GetByID(id);
        }

        /// <summary>
        /// 首页滚屏新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosEdit)]
        [CheckUltraVires]
        public Result FocusAdd(FocusPhotos entity)
        {
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
            entity.CreatorID = entity.UpdatorID = CurrentCMSUser.ID;
            entity.Creator = entity.Updator = CurrentCMSUser.Name;
            return FocusPhotosBusiness.GetInstance.FocusAdd(entity);
        }

        /// <summary>
        /// 首页滚屏修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result FocusUpdate(FocusPhotos entity)
        {
            entity.UpdateTime = DateTime.Now;
            entity.UpdatorID = CurrentCMSUser.ID;
            entity.Updator = CurrentCMSUser.Name;
            return FocusPhotosBusiness.GetInstance.FocusUpdate(entity);
        }


    }
}
