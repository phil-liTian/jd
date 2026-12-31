using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 获取税费信息API 入参
    /// </summary>
    public class CPT_GetTaxInfoRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiTaxParam param { get; set; }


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
    public class ApiTaxParam
    {
        /// <summary>
        /// 下单账号
        /// </summary>
        public string pin { get; set; }

        /// <summary>
        /// sku信息列表
        /// </summary>
        public List<ApiTaxParam_Sku> skuList { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        public Address address { get; set; }
    }

    /// <summary>
    /// 业务参数
    /// </summary>
    public class ApiTaxParam_Sku
    {
        /// <summary>
        /// 商品价格
        /// </summary>
        public double skuPrice { get; set; }

        /// <summary>
        /// 运费分摊价格
        /// </summary>
        public double freightPrice { get; set; }

        /// <summary>
        /// skuid
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int quantity { get; set; }
    }


    /// <summary>
    /// 获取税费信息API 回参
    /// </summary>
    public class CPT_GetTaxInfoResponse
    {
        /// <summary>
        /// 税费总额
        /// </summary>
        public double totalTax { get; set; }

        /// <summary>
        /// 商品税费信息列表
        /// </summary>
        public List<GetTaxInfo_ApiTaxSkuInfo> skuTaxResultList { get; set; }
    }

    /// <summary>
    /// 业务回参
    /// </summary>
    public class GetTaxInfo_ApiTaxSkuInfo
    {
        /// <summary>
        /// 税费金额
        /// </summary>
        public double taxAmount { get; set; }

        /// <summary>
        /// 商品对应uuid编码
        /// </summary>
        public string uuid { get; set; }

        /// <summary>
        /// skuid
        /// </summary>
        public double skuId { get; set; }

        /// <summary>
        /// 税费类型，1：跨境电商综合税-非包税 2：跨境电商综合税-包税
        /// </summary>
        public int taxType { get; set; }
    }
}
