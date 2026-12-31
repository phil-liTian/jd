using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System.Web.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 酒鬼酒活动定制接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomActivityController : BaseApiController
    {
        public CustomActivityController()
        {
        }


        /// <summary>
        /// 获取酒体信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<GetWineBodyResponse>> GetWineBody(GetWineInfoRequest request)
        {
            return await CustomService.GetInstance.GetWineBody(request, UID);
        }

        /// <summary>
        /// 获取风味信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<GetRelishResponse>> GetRelish(GetWineInfoRequest request)
        {
            return await CustomService.GetInstance.GetRelish(request, UID);
        }

        /// <summary>
        /// 获取酒标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetWineLabelResponse> GetWineLabel(GetWineInfoRequest request)
        {
            return CustomService.GetInstance.GetWineLabel(request);

        }

        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetWishesResponse> GetWishes(GetWineInfoRequest request)
        {
            return CustomService.GetInstance.GetWishes(request);

        }

        /// <summary>
        /// 商品预览信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public async Task<ResponseModel<GetCProductPreDataModel>> GetProductPreData(GetCProductPreDataRequest request) {
            return await CustomService.GetInstance.GetProductPreData(request,UID);
        }

        /// <summary>
        /// 获取定制首页相关配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public ResponseModel<GetHomePageConfigModel> GetHomePageConfig(GetHomePageConfigRequest request)
        {
            return CustomService.GetInstance.GetHomePageConfig(request, UID);
        }

        /// <summary>
        /// 获取经销商商品价格相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<GetAgentProductModel>> GetAgentProductInfo(GetAgentProductRequest request) {
            return await CustomService.GetInstance.GetAgentProductInfo(request, UID);
        }

        #region 创世版


        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public ResponseModel<List<GetCustomProductListModel>,long> GetProductList(GetCustomProductListRequest request) {
            return CustomService.GetInstance.GetProductList(request, UID);
        }

        /// <summary>
        /// 获取商品详情-创世版
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public async Task<ResponseModel<CustomProductSModel>> GetProductDetail(long mallId,long productId=0) {
            return await CustomService.GetInstance.GetCreationProduct(mallId, productId,Enum.Custom.ActTypeEnum.Creation, UID);
        }
        
        /// <summary>
        /// 获取商品详情-除私定商品以及品鉴酒之外
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public async Task<ResponseModel<CustomProductSModel>> GetDetail(CustomProductDetailRequest request) {
            return await CustomService.GetInstance.GetCreationProduct(request.MallID, request.ProductID,request.ActType, UID);
        }

        #endregion


        /// <summary>
        /// 获取寄语词库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CustomWishConfigModel>> GetWishConfigs(CustomWishConfigRequest request) {
            return CustomService.GetInstance.GetWishConfigs(request);
        }

        /// <summary>
        /// 获取寄语词库新版- 支持公共寄语库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CustomWishConfigModel>> GetWishConfigsNew(CustomWishConfigNewRequest request)
        {
            return CustomService.GetInstance.GetWishConfigsNew(request);
        }


        #region C端页面参数转短链

        /// <summary>
        /// 获取保存数据key值
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetDataKey() {
            return CustomService.GetInstance.GetDataKey();
        }

        /// <summary>
        /// 保存C端页面参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel SaveArguments(SaveArgumentsRequest request) {
            return CustomService.GetInstance.SaveArguments(request);
        }

        /// <summary>
        /// 获取C端页面参数
        /// </summary>
        /// <param name="uniqueCode"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetArgumentsModel> GetArguments(string uniqueCode)
        {
            return CustomService.GetInstance.GetArguments(uniqueCode);
        }
        #endregion

        /// <summary>
        /// 新商品预览信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken_NotThrow]
        public async Task<ResponseModel<GetCProductPreDataModel>> GetPreData(GetPreDataRequest request)
        {
            return await CustomService.GetInstance.GetPreData(request, UID);
        }
    }
}