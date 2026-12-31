using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    ///   查询订单是否可申请售后API 入参
    /// </summary>
    public class CPT_GetIsCanApplyInfoRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public CanApplyInfoParam canApplyInfoParam { get; set; }

        public CPT_GetIsCanApplyInfoRequest()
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
    /// 订单是否可申请售后业务参数
    /// </summary>
    public class CanApplyInfoParam
    {

        public long skuId { get; set; }

        public string pin { get; set; }

        public long orderId { get; set; }
    }


    /// <summary>
    ///查询订单是否可申请售后API 回参
    /// </summary>
    public class CPT_GetIsCanApplyInfoResponse
    {
        /// <summary>
        /// 售后服务类型列表
        /// </summary>
        public List<CPT_AfsSupportedType> afsSupportedTypes { get; set; }

        /// <summary>
        /// 该订单是否可申请售后 0：不可申请 1：可申请
        /// </summary>
        public int canApply { get; set; }

        /// <summary>
        /// 已经申请售后的数量
        /// </summary>
        public int appliedNum { get; set; }

        /// <summary>
        /// 不可申请提示
        /// </summary>
        public string cannotApplyTip { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public long skuId { get; set; }

        /// <summary>
        /// 开普勒订单号
        /// </summary>
        public long orderId { get; set; }
    }

    /// <summary>
    /// 售后服务类型列表
    /// </summary>
    public class CPT_AfsSupportedType
    {
        /// <summary>
        /// 售后服务类型名称，如退货
        /// </summary>
        public string afsTypeName { get; set; }

        /// <summary>
        /// 售后服务类型编号， 10
        /// </summary>
        public int afsType { get; set; }
    }
}
