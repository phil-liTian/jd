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
    /// 私定二维码功能
    /// </summary>
    public class QRCodeActivityController : BaseApiController
    {

        /// <summary>
        /// 获取私定二维码列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public PageResult<List<GetQRCodeActivityDto>> GetPageList(QRCodeActivityRequest request)
        {
            return QRCodeActivityBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 保存 私定二维码功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result Save(SaveQRCodeActivityRequest request)
        {
            return QRCodeActivityBusiness.GetInstance.SaveQRCodeActivity(request, CurrentCMSUser);
        }

        /// <summary>
        /// 活动上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result Online(QRCodeUpdateRequest request)
        {
            return QRCodeActivityBusiness.GetInstance.UpdateOnline(request, true, CurrentCMSUser);
        }


        /// <summary>
        /// 活动下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result Offline(QRCodeUpdateRequest request)
        {
            return QRCodeActivityBusiness.GetInstance.UpdateOnline(request, false, CurrentCMSUser);
        }

        /// <summary>
        /// 获取私定二维码活动信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>

        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        [HttpGet]
        public Result<GetQRActivityDto> Get(long mallID, long actID)
        {
            return QRCodeActivityBusiness.GetInstance.GetActivity(mallID, actID);
        }
    }
}
