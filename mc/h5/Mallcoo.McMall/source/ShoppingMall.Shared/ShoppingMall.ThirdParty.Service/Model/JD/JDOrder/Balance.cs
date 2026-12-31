using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///余额查询，入参
    /// </summary>
    public class BalanceRequest : BaseRequest
    {
        public BalanceRequest()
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
    /// 余额查询，回参
    /// </summary>
    public class BalanceResponse
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string customerId { get; set; }

        /// <summary>
        /// 余额
        /// </summary>
        public string accountAmount { get; set; }
    }
}
