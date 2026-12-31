using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    /// 回传客户发货信息API   入参
    /// </summary>
    public class CPT_PostBackLogisticsBillParamRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public LogisticsBillParam logisticsBillParam { get; set; }

        public CPT_PostBackLogisticsBillParamRequest()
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
    /// 业务参数
    /// </summary>
    public class LogisticsBillParam
    {
        public string pin { get; set; }

        /// <summary>
        /// 售后服务单ID，对应到Refund3TPMapping的serviceID
        /// </summary>
        public long afsServiceId { get; set; }

        /// <summary>
        /// 物流公司
        /// </summary>
        public string logisticsCompany { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        public string waybillCode { get; set; }

        /// <summary>
        /// 运单发货日期
        /// </summary>
        public string sendGoodsDate { get; set; }
    }

    /// <summary>
    ///回传客户发货信息API   回参
    /// </summary>
    public class CPT_PostBackLogisticsBillParamResponse
    {
        /// <summary>
        /// 回传结果描述
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 回传结果
        /// </summary>
        public bool postBackResult { get; set; }
    }
}
