using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.XinHe.Request;
using ShoppingMall.ContractModel.XinHe.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.XinHe
{
    /// <summary>
    /// 星河 科传商品同步通知
    /// </summary>
    [RoutePrefix("XinHe")]
    public class ProductSyncNotifyController : BaseApiController
    {
        /// <summary>
        /// 商品同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Produtc/Sync/Notify")]
        public async Task<ResponseModel> ProdutcSync(XinHeProdutcSyncRequest request)
        {
            return await ProductService.GetInstance.ProdutcSyncForXinHe(request);
        }

        /// <summary>
        /// 根据支付单号获取订单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Shop/PayAmount")]
        public ResponseModel<List<XinHeGetOrderShopModel>> GetOrderShopPayAmount(XinHeGetOrderShopRequest request)
        {
            return OrderService.GetInstance.GetOrderShopPayAmount(request);
        }

        /// <summary>
        /// 根据支付中心退款单ID 获取退单商户支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/Shop/RefundAmount")]
        public ResponseModel<XinHeGetRefundShopModel> GetOrderShopPayAmount(XinHeGetRefundShopRequest request)
        {
            return OrderService.GetInstance.GetRefundShopPayAmount(request);
        }

    }
}
