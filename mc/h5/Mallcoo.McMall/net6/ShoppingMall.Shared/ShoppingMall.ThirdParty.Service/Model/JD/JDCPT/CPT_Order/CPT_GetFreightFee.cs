using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    ///  获取运费API 入参
    /// </summary>
    public class CPT_GetFreightFeeRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol protocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiFreightFeeParam apiFreightFeeParam { get; set; }


        public CPT_GetFreightFeeRequest()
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

    public class ApiFreightFeeParam
    {
        /// <summary>
        /// 支付方式。固定传2：在线支付
        /// </summary>
        public int paymentType { get; set; }

        /// <summary>
        /// pin下单账号,如jd_461d06fc0cb6c
        /// </summary>
        public string pin { get; set; }

        /// <summary>
        /// 当前商品总金额，单位：元
        /// </summary>
        public double orderFee { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        public Address address { get; set; }

        /// <summary>
        /// 商品信息集合
        /// </summary>
        public List<CPT_OrderSku> skuList { get; set; }
    }

    /// <summary>
    /// 商品信息集合
    /// </summary>
    public class CPT_OrderSku
    {
        /// <summary>
        /// 商品价格 单位：元
        /// </summary>
        public double skuPrice { get; set; }

        /// <summary>
        /// 京东商品编号
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string skuName { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int quantity { get; set; }

        /// <summary>
        /// 分摊税费（元交易）
        /// </summary>
        public decimal taxPrice { get; set; }

    }

    /// <summary>
    /// 批量获取sku价格接口回参
    /// </summary>
    public class CPT_GetFreightFeeResponse
    {
        /// <summary>
        /// 运费
        /// </summary>
        public double freightFee { get; set; }
    }
}
