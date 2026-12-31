using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 获取兄弟SKU列表API 入参
    /// </summary>
    public class CPT_GetBrotherListRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiBrotherListParam apiBrotherListParam { get; set; }


        public CPT_GetBrotherListRequest()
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

    public class ApiBrotherListParam
    {
       public List<string> skuIdSet { get; set; }
    }

    /// <summary>
    /// 批量获取sku价格接口回参
    /// </summary>
    public class CPT_GetBrotherListResponse
    {
        /// <summary>
        /// 若sku兄弟关系查询失败（isSuccess!=true），则返回原因
        /// </summary>
        public string errorMessage { get; set; }

        /// <summary>
        /// 入参skuId
        /// </summary>
        public long skuId { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>

        public bool isSuccess { get; set; }

        /// <summary>
        /// 兄弟sku集合
        /// </summary>
        public List<string> brotherSkuIds { get; set; }
    }
}
