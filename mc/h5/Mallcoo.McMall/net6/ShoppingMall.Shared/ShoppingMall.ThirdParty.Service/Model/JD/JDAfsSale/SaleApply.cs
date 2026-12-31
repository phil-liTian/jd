using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 申请售后，入参
    /// </summary>
    public class SaleApplyRequest : BaseRequest
    {
        /// <summary>
        /// : 40:7:
        /// </summary>
        public string deliveryEnum { get; set; }

        /// <summary>
        ///  订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 售后商品数量
        /// </summary>
        public int skuNum { get; set; }

        /// <summary>
        /// 申请售后描述
        /// </summary>
        public string questionDesc { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        public Address addressDto { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }
        
        public SaleApplyRequest(long uid)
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
    /// 申请售后，回参
    /// </summary>
    public class SaleApplyResponse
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
