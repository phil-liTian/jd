using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///发起支付，入参
    /// </summary>
    public class OrderPayRequest : BaseRequest
    {
        /// <summary>
        /// 待支付订单号
        /// </summary>
        public string orderId { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public OrderPayRequest()
        {
        }

        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return false;
            }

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
    /// 发起支付，回参
    /// </summary>
    public class OrderPayResponse
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 支付代扣是否成功
        /// </summary>
        public bool flag { get; set; }
    }
}
