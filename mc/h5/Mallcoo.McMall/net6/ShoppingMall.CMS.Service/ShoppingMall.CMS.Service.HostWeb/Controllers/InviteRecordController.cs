using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 邀请好友开卡记录
    /// </summary>
    public class InviteRecordController : BaseApiController
    {
        /// <summary>
        /// 获取分页列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        [CheckUltraVires]
        public Result<PageResult<List<GetInviteListModel>>> GetList(GetInviteListRequest request)
        {
            return InviteRecordBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取记录明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        [CheckUltraVires]
        public Result<List<GetInviteDetailsModel>> GetInviteDetails(GetInviteDetailsRequest request)
        {
            return InviteRecordBusiness.GetInstance.GetInviteDetails(request);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.InviteRecord)]
        [CheckUltraVires]
        public async Task<Result> Export(GetInviteListRequest request)
        {
            return await InviteRecordBusiness.GetInstance.Export(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }
    }
}
