using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 品鉴会申请Controller
    /// </summary>
    public class WineTasteActivityController : BaseApiController
    {
        /// <summary>
        /// 获取品鉴会活动申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public PageResult<List<GetWineTasteActModel>> GetWineTasteActList(GetWineTasteActListRequest request)
        {
            return WineTasteActivityBusiness.GetInstance.GetWineTasteActList(request);
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<Result> ExportExcel(GetWineTasteActListRequest request)
        {
            return await WineTasteActivityBusiness.GetInstance.ExportExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }


        /// <summary>
        /// 创建品鉴会三五好友活动成功后记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result SaveAddConfigSuccess(SaveAddConfigSuccessRequest request)
        {
            return WineTasteActivityBusiness.GetInstance.SaveAddConfigSuccess(request, CurrentCMSUser);
        }
    }
}