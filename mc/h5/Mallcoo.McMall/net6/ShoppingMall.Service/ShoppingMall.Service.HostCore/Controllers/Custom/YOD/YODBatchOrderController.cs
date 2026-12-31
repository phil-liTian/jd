using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Service.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom.YOD
{
    /// <summary>
    /// 批量下单相关
    /// </summary>
    [Route("[controller]")]
    public class YODBatchOrderController : BaseApiController
    {
        /// <summary>
        /// 获取用户批量下单列表（分销返点使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetBatchOrders")]
        public ResponseModel<List<GetBatchOrdersVO>> GetBatchOrders(YODGetBatchOrderRequest request) {
            return BatchCustomOrderService.GetInstance.GetBatchOrders(request);
        }

        /// <summary>
        /// 获取批量订单发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOrderInvoice")]
        public ResponseModel<List<YODGetBatchOrderInvoiceVO>> GetBatchOrderInvoice(YODBatchOrderInvoiceRequest request) {
            return BatchCustomOrderService.GetInstance.GetBatchOrderInvoice(request);
        }
    }
}
