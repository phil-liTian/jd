using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酒窖相关
    /// </summary>
    public class WineCellarController : BaseApiController
    {
        /// <summary>
        /// 后台 -  寄存单列表(酒窖列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.WineCellarList, PermissionType.JiuCustom)]
        public Result<GetWineCellarListResponse> GetWineCellarList(GetWineCellarListRequest request)
        {
            return WineCellarBusiness.GetInstance.GetWineCellarList(request);
        }

        /// <summary>
        /// 后台 -  寄存单明细(酒窖明细)
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.WineCellarDetail, PermissionType.JiuCustom)]
        [HttpPost]
        [HttpGet]
        public Result<GetWineCellarGetDetailResponse> GetWineCellarDetail(long wineCellarID)
        {
            return WineCellarBusiness.GetInstance.GetWineCellarDetail(wineCellarID);
        }

    
        /// <summary>
        /// 后台 -  寄存单明细导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<Result> Export(GetWineCellarListRequest request)
        {
            return await WineCellarBusiness.GetInstance.Export(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }
    }
}
