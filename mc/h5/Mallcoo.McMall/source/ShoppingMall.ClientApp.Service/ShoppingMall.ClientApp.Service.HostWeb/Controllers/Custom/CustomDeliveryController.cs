using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 出库单相关
    /// </summary>
    public class CustomDeliveryController : BaseApiController
    {

        /// <summary>
        /// 出库单取消
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel CellarDeliveryCancel(CellarDeliveryCancelRequest request)
        {
            return CustomDeliveryService.GetInstance.DeliveryCancel(request, UID);
        }

        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request">接口入参对象</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateCustomizeInfo(UpdateCustomizForDeliveryRequest request)
        {
            return CustomDeliveryService.GetInstance.UpdateCustomize(request, UID);
        }

        /// <summary>
        /// 获取寄送定制信息预览页信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetDeliveryPreDataModel> GetDeliveryPreData(GetDeliveryPreDataRequest request) {
            return CustomDeliveryService.GetInstance.GetDeliveryPreData(request, UID);
        }


        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateReceiveAddress(UpdateDeliveryAddressRequest request)
        {
            return CustomDeliveryService.GetInstance.UpdateReceiveAddress(request, UID);
        }
    }
}
