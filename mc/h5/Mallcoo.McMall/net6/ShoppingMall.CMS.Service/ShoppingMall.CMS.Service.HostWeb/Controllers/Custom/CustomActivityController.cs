using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 商品定制活动
    /// </summary>
    public class CustomActivityController : BaseApiController
    {

        /// <summary>
        /// 保存商品定制活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result SaveActivity(SaveCustomActivityRequest request)
        {
            return CustomActivityBusiness.GetInstance.SaveActivity(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetCustomActivityDto> GetInfo(GetCustomActivityRequest request)
        {
            return CustomActivityBusiness.GetInstance.GetInfo(request.MallID, request.ID);
        }


        /// <summary>
        /// 获取定制商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<PageResult<List<GetCustomActListDto>>> GetPageList(GetCustomActListRequest request)
        {
            return CustomActivityBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 活动上线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Online(UpdCustomActRequest request) {
            return CustomActivityBusiness.GetInstance.UpdateOnline(request,true,CurrentCMSUser);
        }

        /// <summary>
        /// 活动下线
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Offline(UpdCustomActRequest request)
        {
            return CustomActivityBusiness.GetInstance.UpdateOnline(request, false, CurrentCMSUser);
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result Del(UpdCustomActRequest request)
        {
            return CustomActivityBusiness.GetInstance.DelActivity(request, CurrentCMSUser);
        }

        #region 创世版
        /// <summary>
        /// 保存商品定制活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public Result SaveCreationAct(SaveCreationActRequest request)
        {
            return CustomActivityBusiness.GetInstance.SaveCreationAct(request, CurrentCMSUser);
        }
        #endregion

        /// <summary>
        /// 获取私定活动商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetCustomProductModel>> GetCustomProducts(long mallID) {
            return CustomActivityBusiness.GetInstance.GetCustomProducts(mallID);
        }

        /// <summary>
        /// 获取酒标（徽标）配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetLabelConfigModel>> GetLabelConfigs(long mallID) {
            return CustomActivityBusiness.GetInstance.GetLabelConfigs(mallID, CustomConfigType.WineLabel);
        }

        /// <summary>
        /// 获取酒标背景（酒标）配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetLabelConfigModel>> GetLabelBackConfigs(long mallID) {
            return CustomActivityBusiness.GetInstance.GetLabelConfigs(mallID, CustomConfigType.WineLabelBack);
        }

        /// <summary>
        /// 获取酒体说明
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<string> WineBodyDesc(GetWineBodyDescRequest request) {
            return CustomActivityBusiness.GetInstance.GetWineBodyDesc(request);
        }

        /// <summary>
        /// 修改商品生产车间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result UpdateActWorkShop(UpdateActWorkShopRequest request) {
            return CustomActivityBusiness.GetInstance.UpdateActWorkShop(request,CurrentCMSUser);
        }
    }
}
