using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 素材库配置
    /// </summary>
    public class MaterialController : BaseApiController
    {

        #region 公共寄语
        /// <summary>
        /// 公共寄语列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public PageResult<List<PubWishesModel>> PubWish_GetList(PubWishGetListRequest request)
        {
            return MaterialBusiness.GetInstance.PubWishGetList(request);
        }

        /// <summary>
        /// 获取单个公共寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public Result<PubWishesModel> PubWish_GetOne(MaterialBaseRequest request)
        {
            return MaterialBusiness.GetInstance.PubWishGetOne(request);
        }

        /// <summary>
        /// 保存公共寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public Result PubWish_Save(PubWishSaveRequest request) {
            return MaterialBusiness.GetInstance.PubWishSave(request, CurrentCMSUser);
        }

        /// <summary>
        /// 删除单个公共寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public Result PubWish_Del(MaterialBaseRequest request)
        {
            return MaterialBusiness.GetInstance.PubWishDel(request, CurrentCMSUser);
        }

        #endregion

        #region 公共酒标、徽标
        /// <summary>
        /// 公共酒标、徽标列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public PageResult<List<PubLabelModel>> PubLabel_GetList(PubLabelGetListRequest request)
        {
            return MaterialBusiness.GetInstance.PubLabelGetList(request);
        }

        /// <summary>
        /// 获取单个公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public Result<PubLabelModel> PubLabel_GetOne(MaterialBaseRequest request)
        {
            return MaterialBusiness.GetInstance.PubLabelGetOne(request);
        }

        /// <summary>
        /// 保存公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public Result PubLabel_Save(PubLabelSaveRequest request)
        {
            return MaterialBusiness.GetInstance.PubLabelSave(request, CurrentCMSUser);
        }

        /// <summary>
        /// 删除单个公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialOperate)]
        public Result PubLabel_Del(MaterialBaseRequest request)
        {
            return MaterialBusiness.GetInstance.PubLabelDel(request, CurrentCMSUser);
        }

        #endregion

        #region 公共瓶身图
        /// <summary>
        /// 公共瓶身图列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MaterialList)]
        public PageResult<List<GetCustomPrePhotoDto>> PubPrePhoto_GetList(PubPrePhotoGetListRequest request)
        {
            return CustomPrePhotoBusiness.GetInstance.GetCustomPrePhoto_Pub(request);
        }

        #endregion

    }
}
