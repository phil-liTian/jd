using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 查询商品是否可退货，入参
    /// </summary>
    public class GetAfsSaleTypeRequest : BaseRequest
    {
        /// <summary>
        ///  订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 江湖商品ID
        /// </summary>
        public string skuId { get; set; }

        public ClientInfo clientInfo { get; set; }
        
        public GetAfsSaleTypeRequest(long uid)
        {
            var ServerInfo = Common.CommonUtil.GetLocalServerInfo();

            this.clientInfo = new ClientInfo()
            {
                userId = uid.ToString(),
                userIP = ServerInfo.Item2,
                serverName = ServerInfo.Item1,
                serverIP = ServerInfo.Item2,
            };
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
    /// 查询商品是否可退货，回参
    /// </summary>
    public class GetAfsSaleTypeResponse
    {
        /// <summary>
        /// 是否可以售后
        /// </summary>
        public bool services { get; set; }

        /// <summary>
        /// 售后类型 10： 退货
        /// </summary>
        public string serviceEnum { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string deliveryEnum { get; set; }

    }
}
