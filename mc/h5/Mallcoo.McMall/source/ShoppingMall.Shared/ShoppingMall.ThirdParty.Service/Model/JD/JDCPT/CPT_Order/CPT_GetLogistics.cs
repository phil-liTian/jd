using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    ///  获取订单物流轨迹API 入参
    /// </summary>
    public class CPT_GetLogisticsRequest : BaseRequest
    {
        public long customerId { get; set; }

        public string clientPort { get; set; }

        public long channelId { get; set; }

        public string traceId { get; set; }

        public string clientIp { get; set; }

        public string appKey { get; set; }

        public string pin { get; set; }

        public long orderId { get; set; }


        public CPT_GetLogisticsRequest()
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
    /// 获取订单物流轨迹API 回参
    /// </summary>
    public class CPT_GetLogisticsResponse
    {
        /// <summary>
        /// 物流公司名称
        /// </summary>
        public string logisticsName { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        public string waybillCode { get; set; }

        /// <summary>
        /// 物流轨迹节点集合
        /// </summary>
        public List<CPT_OperatorNode> operatorNodeList { get; set; }
    }

    /// <summary>
    /// 物流轨迹节点集合
    /// </summary>
    public class CPT_OperatorNode
    {
        /// <summary>
        /// 详细信息
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 阶段状态,如派送中、运输中等状态
        /// </summary>
        public string groupState { get; set; }

        /// <summary>
        /// 扫描状态
        /// </summary>
        public string scanState { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public long msgTime { get; set; }

    }
}
