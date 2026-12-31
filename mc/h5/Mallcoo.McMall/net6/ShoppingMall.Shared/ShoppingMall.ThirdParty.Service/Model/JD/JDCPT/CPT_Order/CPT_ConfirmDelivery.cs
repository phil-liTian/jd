using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    ///  订单确认收货 入参
    /// </summary>
    public class CPT_ConfirmDeliveryRequest : BaseRequest
    {
        public long customerId { get; set; }

        public string clientPort { get; set; }

        public long channelId { get; set; }

        public string traceId { get; set; }

        public string clientIp { get; set; }

        public string appKey { get; set; }

        public string pin { get; set; }

        public long orderId { get; set; }


        public CPT_ConfirmDeliveryRequest()
        {
        }
        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }

    }


    /// <summary>
    /// 订单确认收货 回参
    /// </summary>
    public class CPT_ConfirmDeliveryResponse
    {
        
    }

}
