using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    ///  获取配送方式API 入参
    /// </summary>
    public class CPT_GetShipmentTypeRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol protocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiShipmentTypeParam apiShipmentTypeParam { get; set; }


        public CPT_GetShipmentTypeRequest()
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

    public class ApiShipmentTypeParam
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
        /// 地址信息
        /// </summary>
        public Address address { get; set; }

        /// <summary>
        /// 商品信息集合
        /// </summary>
        public List<CPT_OrderSku> skuList { get; set; }
    }

    /// <summary>
    /// 获取配送方式API回参
    /// </summary>
    public class CPT_GetShipmentTypeResponse
    {
        /// <summary>
        /// 配送方式。1：京东配送 2：京配转三方配送 3：第三方配送 4：普通快递配送 9：不支持配送
        /// </summary>
        public int shipmentType { get; set; }

        /// <summary>
        /// 配送方式明细列表
        /// </summary>
        public List<CPT_ShipmentInfo> shipmentInfoList { get; set; }
    }

    /// <summary>
    /// 配送方式明细列表
    /// </summary>
    public class CPT_ShipmentInfo
    {
        /// <summary>
        /// skuId
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 配送方式明细
        /// </summary>
        public CPT_ShipmentDetail shipmentDetail { get; set; }
    }

    /// <summary>
    /// 配送方式明细
    /// </summary>
    public class CPT_ShipmentDetail
    {
        /// <summary>
        /// 配送方式
        /// </summary>
        public int shipmentType { get; set; }

        /// <summary>
        /// 附件sku信息列表
        /// </summary>
        public List<CPT_Attachment> attachmentList { get; set; }

        /// <summary>
        /// 赠品sku列表
        /// </summary>
        public List<CPT_GiftShipmentType> giftList { get; set; }
    }

    /// <summary>
    /// 附件sku信息列表
    /// </summary>
    public class CPT_Attachment
    { 
    
        public string skuId { get; set; }

        public int shipmentType { get; set; }
    }

    /// <summary>
    /// 赠品sku列表
    /// </summary>
    public class CPT_GiftShipmentType
    {
        public string skuId { get; set; }

        public int shipmentType { get; set; }
    }


}
