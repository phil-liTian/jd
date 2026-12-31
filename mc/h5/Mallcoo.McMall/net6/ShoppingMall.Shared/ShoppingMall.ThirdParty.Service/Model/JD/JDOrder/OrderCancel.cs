using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///取消订单&退款接口，入参
    /// </summary>
    public class OrderCancelRequest : BaseRequest
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 渠道，默认用2: VOP订单
        /// </summary>
        public long channel { get; set; }

        /// <summary>
        /// 售后类型 1: 取消订单
        /// </summary>
        public int afterSaleType { get; set; }

        /// <summary>
        /// 取消订单原因
        /// </summary>
        public string cancelReason { get; set; }

        public OrderCancelRequest()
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
    /// 取消订单&退款接口，回参
    /// </summary>
    public class OrderCancelResponse
    {
        /// <summary>
        /// 订单号， 返回值则表示取消成功
        /// </summary>
       public string orderNo { get; set; }
    }
}
