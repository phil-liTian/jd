using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Service.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom.YOD
{
    /// <summary>
    /// 酉无忌分销app  商品相关接口
    /// </summary>
    [RoutePrefix("YOD")]
    public class YODProductController : BaseApiController
    {
        /// <summary>
        /// 定制活动商品列表-分销app
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("Product/GetList")]
        public ResponseModel<List<YODGetProductNewArrivalVO>> GetList(YODGetProductListRequest request)
        {
            return YODProductService.GetInstance.GetList(request.MallID);
        }

        /// <summary>
        /// 商品详情-分销app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Detail")]
        public ResponseModel<YODGetProductDetailVO> GetProductDetail(YODGetProductDetailRequest request)
        {
            return YODProductService.GetInstance.GetProductDetail(request.MallID, request.ProductID);
        }


        /// <summary>
        /// 获取定制活动商品sku分页列表-分销mp
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Sku/GetList")]
        public ResponseModel<YODGetSkuListVO> GetSkuList(YODGetSkuListRequest request) {
            return YODProductService.GetInstance.GetSkuList(request);
        }

        /// <summary>
        /// 根据skuID集合获取商品信息-分销mp
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Sku/GetListByIds")]
        public ResponseModel<List<ProductSkuVO>> GetSkuByIds(YODGetProductByIdRequest request) {
            return YODProductService.GetInstance.GetSkuByIds(request);
        }

        /// <summary>
        /// 订货时扣减库存-分销app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Inventory/Deduct")]
        public ResponseModel InventoryDeduct(YODStockDeductRequest request)
        {
            return YODProductService.GetInstance.InventoryDeduct(request);
        }

        /// <summary>
        /// 订货时归还库存-分销app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Inventory/Recovery")]
        public ResponseModel InventoryRecovery(YODStockRecoveryRequest request)
        {
            return YODProductService.GetInstance.InventoryRecovery(request);
        }

        /// <summary>
        /// 获取商品基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/Info/List")]
        public ResponseModel<List<YODGetProductInfoVO>> GetList(YODGetProductInfoRequest request) {
            return YODProductService.GetInstance.GetList(request);
        }
    }
}
