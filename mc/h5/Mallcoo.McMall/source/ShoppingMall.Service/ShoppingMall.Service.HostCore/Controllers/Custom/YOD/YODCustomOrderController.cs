using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Service.YOD;
using System.Collections.Generic;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom.YOD
{
    /// <summary>
    /// 订单相关
    /// </summary>
    [RoutePrefix("YOD")]
    public class YODCustomOrderController : BaseApiController
    {
        /// <summary>
        /// 订单列表-分销
        /// </summary>
        /// <param name="request"></param>
        [HttpPost]
        [Route("Order/GetListByIds")]
        public ResponseModel<List<CustomOrderListVO>> GetOrderListByIds(YODGetListByOrderIdsRequest request)
        {
            return YODOrderService.GetInstance.GetCustomOrderByOrderIds(request);
        }


        /// <summary>
        /// 订单分账 -erp 接入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/SubAccount")]
        public ResponseModel OrderSubAccount(OrderSubAccountRequest request) {
            return YODOrderService.GetInstance.OrderSubAccount(request);
        }

        /// <summary>
        /// 垫货后归还库存(并返回券优惠积分)-分销app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/PromotionWithBackStock")]
        public ResponseModel<List<PromotionWithBackStockDTO>> PromotionWithBackStock(PromotionWithBackStockRequest request)
        {
            return YODOrderService.GetInstance.PromotionWithBackStock(request);
        }
    }
}
