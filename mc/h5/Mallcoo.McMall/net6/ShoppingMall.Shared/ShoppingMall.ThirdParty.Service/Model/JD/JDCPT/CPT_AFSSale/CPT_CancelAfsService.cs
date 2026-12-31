using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    /// 售后服务单取消API  入参
    /// </summary>
    public class CPT_CancelAfsServiceRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public CancelAfsServiceParam cancelAfsServiceParam { get; set; }

        public CPT_CancelAfsServiceRequest()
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
    public class CancelAfsServiceParam
    {
        public string pin { get; set; }

        /// <summary>
        /// 售后服务单ID，对应到Refund3TPMapping的serviceID
        /// </summary>
        public long afsServiceId { get; set; }
    }

    /// <summary>
    ///售后服务单申请API  回参
    /// </summary>
    public class CPT_CancelAfsServiceResponse
    {
    }
}
