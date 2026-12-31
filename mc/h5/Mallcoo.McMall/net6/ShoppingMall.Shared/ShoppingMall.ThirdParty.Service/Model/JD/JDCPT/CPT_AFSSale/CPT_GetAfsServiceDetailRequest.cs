using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    ///  获取售后服务单详情API  入参
    /// </summary>
    public class CPT_GetAfsServiceDetailRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public AfsServiceDetailParam afsServiceDetailParam { get; set; }

        public CPT_GetAfsServiceDetailRequest()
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
    public class AfsServiceDetailParam
    {
        public string pin { get; set; }

        /// <summary>
        /// 售后服务单ID，对应到Refund3TPMapping的serviceID
        /// </summary>
        public long afsServiceId { get; set; }
    }

    /// <summary>
    /// 获取售后服务单详情API  回参
    /// </summary>
    public class CPT_GetAfsServiceDetailResponse
    {
        /// <summary>
        /// 处理结果
        /// </summary>
        public int processResult { get; set; }

        /// <summary>
        /// 审核结果
        /// </summary>
        public int approveResult { get; set; }

        /// <summary>
        /// 售后服务类型id退货(10)，换货(20)
        /// </summary>
        public int afsType { get; set; }

        /// <summary>
        /// 售后返件类型 1：客户发货
        /// </summary>
        public int returnWareType { get; set; }

        /// <summary>
        /// 服务单状态
        /// </summary>
        public int afsServiceState { get; set; }

        /// <summary>
        /// 处理环节
        /// </summary>
        public int afsServiceStep { get; set; }

    }
}
