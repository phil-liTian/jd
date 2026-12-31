using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Category;
using ShoppingMall.CMS.BusinessModel.Category.Request;
using ShoppingMall.CMS.BusinessModel.Category.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryController : BaseApiController
    {

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TakeOutProduct)]
        [CheckUltraVires]
        public Result<Page<GetCategoryListDto>> GetList(GetCategoryListRequest request)
        {
            return CategoryBusiness.GetInstance.GetList(request);
        }


        /// <summary>
        /// 保存分类数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TakeOutProduct)]
        [CheckUltraVires]
        public Result SaveData(SaveCategoryRequest request) {
            return CategoryBusiness.GetInstance.SaveData(request,CurrentCMSUser);
        }

        /// <summary>
        /// 启用上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TakeOutProduct)]
        [CheckUltraVires]
        public Result Online(UpdCategoryStatusRequest request) {
            return CategoryBusiness.GetInstance.UpdateStatus(request,Mc.Mall.Enum.Status.Normal, CurrentCMSUser);
        }

        /// <summary>
        /// 禁用下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TakeOutProduct)]
        [CheckUltraVires]
        public Result Offline(UpdCategoryStatusRequest request) {
            return CategoryBusiness.GetInstance.UpdateStatus(request,Mc.Mall.Enum.Status.Freezed, CurrentCMSUser);
        }

        /// <summary>
        /// 获取餐饮下拉数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TakeOutProduct)]
        [CheckUltraVires]
        public Result<List<GetCategorySelectDto>> GetCategorySelect(GetCategorySelectRequest request) {
            return CategoryBusiness.GetInstance.GetCategorySelect(request);
        }
    }
}
