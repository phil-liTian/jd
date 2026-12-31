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
using System.Web.Http;
using ShoppingMall.Enum;
using ShoppingMall.Entity;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商品详情
    /// </summary>
    [Route("[controller]")]
    public class ProductController : BaseApiController
    {

        private ProductLabelActivityService productLabelActivityService;

        private ProductService productService;
        public ProductController()
        {
            productService = new ProductService();
            productLabelActivityService = new ProductLabelActivityService();
        }

        #region 商品列表 详情
        /// <summary>
        /// 商品信息列表
        /// </summary>
        /// <param name="categoryId">分类ID</param>
        /// <param name="typeId">排序ID（1：新品，201：价格降序，202：价格升序，301：积分降序，302：积分升序）</param>
        /// <param name="pi">当前页码</param>
        /// <param name="ps">每页显示条数</param>
        /// <param name="pNameLike">商品名称模糊匹配</param>
        /// <param name="iCan">我能兑换开启</param>
        /// <param name="myBonus">我当前的积分</param>
        /// <param name="miniIndex">是否是小程序首页，用于小程序首页瀑布流</param>
        /// <param name="categoryType">分类类型 1： 精选分类 2：一级分类， 默认为1</param>
        /// <param name="parentCategoryID">一级分类ID，当且仅当categroyType=2时有效，0表示全部一级分类</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public ResponseModel<ProductResponse> GetList(long? categoryId, int typeId = 1, int pi = 1, int ps = 10, string pNameLike = null, bool iCan = false, decimal myBonus = 0, bool miniIndex = false, int categoryType = 1, long parentCategoryID = 0)
        {
            int page = 0;
            var data = ProductService.GetInstance.GetList(MallID, out page, categoryId, typeId, pi, ps, pNameLike, iCan, myBonus, ShopID, miniIndex, categoryType, parentCategoryID, includePromotion: true);
            ResponseModel<ProductResponse> response = new ResponseModel<ProductResponse>(data);
            response.Data.page = page;
            return response;
        }

        /// <summary>
        /// 商品信息列表 新
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetProductList")]
        public ResponseModel<ProductResponse> GetProductList([FromBody] GetProductListRequest request)
        {
            if (request == null)
            {
                var result= new ResponseModel<ProductResponse>();
                result.Code = Code.CodeEnum.SystemBusy;
                result.Message = "服务繁忙，请稍后";
                return result;
            }
            int page = 0;
            var data = ProductService.GetInstance.GetList(MallID, out page, request.categoryId, request.typeId, request.pi, request.ps, request.pNameLike, request.iCan, request.myBonus, request._sid, request.miniIndex, request.categoryType, request.parentCategoryID, request.refIds, request.refType, request.productID, request.Platform, bonusFilterType:request.BonusFilterType);
            ResponseModel<ProductResponse> response = new ResponseModel<ProductResponse>(data);
            response.Data.page = page;
            return response;
        }

        ///// <summary>
        ///// 商品信息列表V3
        ///// 注：其它两个版本要淘汰掉
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[System.Web.Http.HttpPost]
        //public ResponseModel<GetProductListResponse> GetListV3(GetProductListRequest request)
        //{
        //    int page = 0;
        //    var data = ProductService.GetInstance.GetList(MallID, out page, request.categoryId, request.typeId, request.pi, request.ps, request.pNameLike, request.iCan, request.myBonus, request._sid, request.miniIndex, request.categoryType, request.parentCategoryID, request.refIds, request.refType);
        //    ResponseModel<GetProductListResponse> response = new ResponseModel<GetProductListResponse>()
        //    {
        //        Data = Mc.Util.ModelConverter.ConvertObject<ProductResponse, GetProductListResponse>(data)
        //    };
        //    response.Data.page = page;
        //    return response;
        //}


        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <param name="supportSeckill">true|支持秒杀功能，false|不支持秒杀功能（兼容旧版本小程序及h5）</param>
        /// <param name="supportGA">true|支持拼团功能，false|不支持拼团功能（兼容旧版本小程序及h5）</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public ResponseModel<ProductSModel> GetDetail(long id, long seckillID = 0, string propertyValueIds = null, bool supportSeckill = false, long uid = 0, bool supportGA = false, long gaID = 0, long gOrderID = 0)
        {
            var res = ProductService.GetInstance.GetDetailExt(MallID, id, seckillID, propertyValueIds, supportSeckill, uid, 0, supportGA, gaID, gOrderID);
            ResponseModel<ProductSModel> response = new ResponseModel<ProductSModel>(res.Data);
            if (res.Code != Code.CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
            }
            else
            {
                //视频地址拼接
                response.Data.VideoUrl = ProductService.GetInstance.GetVideoFullSrc(WebConfig.VideoBaseUrl + WebConfig.VideoFolder + "/", res.Data.VideoUrl);
            }
            return response;
        }

        /// <summary>
        /// 获取商品详情 接口 新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="seckillID"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="supportSeckill"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("GetProductDetail")]
        public ResponseModel<ProductSModel> GetProductDetail(long id, long seckillID = 0, string propertyValueIds = null, bool supportSeckill = false, bool supportGA = false, long gaID = 0, long gOrderID = 0, DeliveryChannelType platform = 0)
        {
            var res = ProductService.GetInstance.GetDetailExt(MallID, id, seckillID, propertyValueIds, supportSeckill, UID, 1, supportGA, gaID, gOrderID, platform);
            ResponseModel<ProductSModel> response = new ResponseModel<ProductSModel>(res.Data);
            if (res.Code != Code.CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
            }
            else
            {
                //视频地址拼接
                response.Data.VideoUrl = ProductService.GetInstance.GetVideoFullSrc(WebConfig.VideoBaseUrl + WebConfig.VideoFolder + "/", res.Data.VideoUrl);
            }

            return response;
        }

        /// <summary>
        /// 获取商品详情 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("get/detail")]
        public ResponseModel<ProductSModel> GetProductDetail(GetProductDetailRequest request)
        {
            var res = ProductService.GetInstance.GetDetailExt(request.MallID, request.ID, request.SeckillID, request.PropertyValueIds, request.SupportSeckill, UID, 2, request.SupportGA, request.GaID, request.GOrderID, request: request);
            ResponseModel<ProductSModel> response = new ResponseModel<ProductSModel>(res.Data);
            if (res.Code != Code.CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
            }
            else
            {
                //视频地址拼接
                response.Data.VideoUrl = ProductService.GetInstance.GetVideoFullSrc(WebConfig.VideoBaseUrl + WebConfig.VideoFolder + "/", res.Data.VideoUrl);
            }

            return response;
        }

        /// <summary>
        /// 获取商品优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/promotion")]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<ProductPromotionModel> GetPromotion(GetProductPromotionRequest request)
        {

            return ProductService.GetInstance.GetPromotion(request, UID);
        }


        #endregion


        #region 定制接口

        /// <summary>
        /// 根据商品ID 集合获取商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetProductListByIds")]
        public ResponseModel<List<ProductListByMallIdResponse>> GetProductListByIds(ProductByIdsRequest request)
        {
            var result = new ResponseModel<List<ProductListByMallIdResponse>>();
            try
            {
                result.Data = ProductService.GetInstance.GetProductListByIds(request);
            }
            catch (Exception e)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        #endregion
        #region 获取当前商品支持的会员权限列表
        /// <summary>
        /// 获取当前商品支持的会员权限列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetSupportedCards")]
        [Obsolete]
        public ResponseModel<ProductAuthResponse> GetSupportedCards(long mallID, long productID)
        {
            var data = ProductService.GetInstance.GetSupportedCards(mallID, productID);

            ResponseModel<ProductAuthResponse> response = new ResponseModel<ProductAuthResponse>(data);

            return response;
        }

        #endregion

        #region 商品标签相关

        /// <summary>
        /// 获取商品标签 保留 不再维护
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetProductLabel")]
        public ResponseModel<List<GetProductLabelModel>> GetProductLabel(GetProductLabelRequest request)
        {
            var result = new ResponseModel<List<GetProductLabelModel>>();
            result.Data = productLabelActivityService.GetProductLabel(request);
            return result;
        }

        #endregion

        #region 商品列表获取拓展信息
        /// <summary>
        /// 获取商品拓展信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetExpandForList")]
        public async Task<ResponseModel<GetExpandForListModel>> GetExpandForList(GetProductLabelRequest request)
        {
            var result = new ResponseModel<GetExpandForListModel>();
            result.Data = await ProductService.GetInstance.GetExpandData(request);
            return result;
        }
        #endregion




        #region 商品分享相关

        /// <summary>
        /// 添加商品分享记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("Share")]
        public ResponseModel Share(ProductShareRequest request)
        {
            var result = ShareRecordService.GetInstance.Share(request, UID, Enum.ShareTypeEnum.Product);
            return result;
        }


        /// <summary>
        /// 添加商品浏览记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("Browse")]
        public ResponseModel Browse(ProductBrowseRequest request)
        {
            if (request.ShareSource == 0)
            {
                return new ResponseModel();
            }
            var result = BrowseRecordService.GetInstance.Browse(request, UID, Enum.BrowseTypeEnum.Product);
            return result;
        }

        #endregion

        #region 新商品搜索接口

        /// <summary>
        /// 商品搜索接口
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("Search")]
        public ResponseModel<ProductSearchDTO> Search(ProductSearchRequest request)
        {
            return ProductService.GetInstance.Search(request);
        }
        #endregion

        /// <summary>
        /// 获取商品自提预约时段
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPickUpTimeList")]
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListRequest request)
        {
            return ProductService.GetInstance.GetPickUpTimeList(request);
        }
    }
}