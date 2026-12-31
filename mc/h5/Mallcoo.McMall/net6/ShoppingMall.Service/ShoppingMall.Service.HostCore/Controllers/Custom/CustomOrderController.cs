using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Service.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom
{
    /// <summary>
    /// 定制相关
    /// </summary>
    [Route("CustomOrder")]
    public class CustomOrderController : BaseApiController
    {
        /// <summary>
        /// 更新定制单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("UpdateOrderAddress")]
        public ResponseModel UpdateOrderAddress(UpdateAddressRequest request) {

            return CustomService.GetInstance.UpdateOrderAddress(request);
        }

        /// <summary>
        /// 更新出库单地址信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("UpdateDeliveryAddress")]
        public ResponseModel UpdateDeliveryAddress(UpdateAddressRequest request) {

            return CustomService.GetInstance.UpdateDeliveryAddress(request);
        }

        /// <summary>
        /// 订单发货接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("COrderSend")]
        public ResponseModel COrderSend(CustomSendRequest request)
        {

            return CustomService.GetInstance.COrderSend(request);
        }
    }
}
