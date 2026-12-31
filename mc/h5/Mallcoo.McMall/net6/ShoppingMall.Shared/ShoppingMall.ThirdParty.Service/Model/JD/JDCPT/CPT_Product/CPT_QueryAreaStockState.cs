using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 获取兄弟SKU列表API 入参
    /// </summary>
    public class CPT_QueryAreaStockStateRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public AreaStockStateParam stockStateParam { get; set; }


        public CPT_QueryAreaStockStateRequest()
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

    public class AreaStockStateParam
    {
        /// <summary>
        /// 商品信息列表
        /// </summary>
        public List<SkuQuantity> skuQuantityList { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        public Address address { get; set; }
    }

    /// <summary>
    /// 商品信息列表
    /// </summary>
    public class SkuQuantity
    {
        /// <summary>
        /// 商品数量
        /// </summary>
        public long quantity { get; set; }

        /// <summary>
        /// 京东商品编号
        /// </summary>
        public long skuId { get; set; }

    }

    /// <summary>
    /// 地址信息
    /// </summary>
    public class Address {

        /// <summary>
        /// 京东标准省ID，若使用国标地址固定传0
        /// </summary>
        public long provinceId { get; set; }

        /// <summary>
        /// 京东标准市ID，若使用国标地址固定传0
        /// </summary>
        public long cityId { get; set; }

        /// <summary>
        /// 京东标准县ID，若使用国标地址固定传0
        /// </summary>
        public long countyId { get; set; }

        /// <summary>
        /// 京东标准镇ID，若使用国标地址固定传0
        /// </summary>
        public long townId { get; set; }

        /// <summary>
        /// 详细全地址信息，必须传入
        /// </summary>
        public string fullAddress { get; set; }

        /// <summary>
        /// 加密订单必传，不包含省市县镇的详细地址
        /// </summary>
        public string detailAddress { get; set; }

        /// <summary>
        /// 加密订单必传，省名称
        /// </summary>
        public string provinceName { get; set; }

        /// <summary>
        /// 加密订单必传，市名称
        /// </summary>
        public string cityName { get; set; }

        /// <summary>
        /// 加密订单必传，县名称
        /// </summary>
        public string countyName { get; set; }

        /// <summary>
        /// 镇名称
        /// </summary>
        public string townName { get; set; }

        public Address()
        {
            this.provinceId = 0;
            this.cityId = 0;
            this.countyId = 0;
            this.townId = 0;
        }
    }

    /// <summary>
    /// 批量获取sku价格接口回参
    /// </summary>
    public class CPT_QueryAreaStockStateResponse
    {
        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 请求错误码。成功码：200
        /// </summary>
        public int errCode { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string errMsg { get; set; }

        /// <summary>
        /// 商品对应的库存状态列表
        /// </summary>
        public List<ApiAreaStockState> stockStateList { get; set; }

    }

    /// <summary>
    /// 商品对应的库存状态列表
    /// </summary>
    public class ApiAreaStockState
    {
        /// <summary>
        /// 库存状态。0：无货 1：有货 2：采购中
        /// </summary>
        public int areaStockState { get; set; }

        /// <summary>
        /// 采购中商品的预计到货时间
        /// </summary>
        public string leadTime { get; set; }

        /// <summary>
        /// 库存状态信息（商品及商品对应的库存状态列表）
        /// </summary>
        public SkuQuantity skuQuantity { get; set; }
    }
}
