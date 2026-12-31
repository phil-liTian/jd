using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 批量获取sku价格接口入参
    /// </summary>
    public class CPT_GetSkuPriceInfoListRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiSkuPriceInfoParam skuPriceInfoParam { get; set; }


        public CPT_GetSkuPriceInfoListRequest()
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

    public class ApiSkuPriceInfoParam
    {
       public List<string> skuIdSet { get; set; }
    }

    /// <summary>
    /// 批量获取sku价格接口回参
    /// </summary>
    public class CPT_GetSkuPriceInfoListResponse
    {
        /// <summary>
        /// 客户id，客户唯一身份标识
        /// </summary>
        public long customerId { get; set; }

        /// <summary>
        /// 渠道id，客户对应的细分渠道标识
        /// </summary>
        public long channelId { get; set; }

        /// <summary>
        /// sku价格明细列表
        /// </summary>
        public List<SkuPrice> skuPriceList { get; set; }
    }

    /// <summary>
    /// 价格信息
    /// </summary>
    public class SkuPrice
    {
        /// <summary>
        /// 是否获取价格成功(若成功，则skuPrice字段返回该sku价格；否则，errorMessage字段返回查询失败原因)
        /// </summary>
        public bool isSuccess { get; set; }

        /// <summary>
        /// 若sku价格查询失败（isSuccess!=true），则返回原因
        /// </summary>
        public string errorMessage { get; set; }

        /// <summary>
        /// sku价格，仅获取价格成功时(isSuccess=true)有值,单位:元 小数点后两位
        /// </summary>
        public string skuPrice { get; set; }

        /// <summary>
        /// 京东商品skuId
        /// </summary>
        public string skuId { get; set; }

    }
}
