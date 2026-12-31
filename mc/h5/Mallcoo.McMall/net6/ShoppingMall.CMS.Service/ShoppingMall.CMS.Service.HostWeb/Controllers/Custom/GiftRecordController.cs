using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 转赠相关
    /// </summary>
    public class GiftRecordController : BaseApiController
    {
        /// <summary>
        /// 后台 -  转赠历史列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetGiftListResponse> GetGiftList(GetGiftListRequest request)
        {
            return GiftRecordBusiness.GetInstance.GetGiftList(request);
        }

       
    }
}
