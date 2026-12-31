using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 查询配送信息接口 - 入参
    /// </summary>
    public class LogisticsQueryRequest : BaseRequest
    {
       /// <summary>
       /// 订单号
       /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public LogisticsQueryRequest(long uid)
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
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (string.IsNullOrEmpty(orderNo))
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
    /// 查询配送信息接口 - 回参
    /// </summary>
    public class LogisticsQueryResponse
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 订单商品内容
        /// </summary>
        public List<OrderTrackItem> orderTrack { get; set; }

        /// <summary>
        /// 运单
        /// </summary>
        public List<WayBillCode> waybillCode { get; set; }
    }

    /// <summary>
    /// 订单商品内容 - 子集
    /// </summary>
    public class OrderTrackItem
    {
        /// <summary>
        /// 内容
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 发生时间
        /// </summary>
        public string msgTime { get; set; }

        /// <summary>
        /// 操作人员
        /// </summary>
        public string @operator{get;set;}
    }

    /// <summary>
    /// 运单
    /// </summary>
    public class WayBillCode
    {
        /// <summary>
        /// 父订单号
        /// </summary>
        public string parentId { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        public string deliveryOrderId { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string carrier { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string orderId { get; set; }
    }
}
