using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    /// 申请清关接口 入参
    /// </summary>
    public class CPT_ApplyClearanceRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol protocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiClearanceParam param { get; set; }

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

    public class ApiClearanceParam
    {
        /// <summary>
        /// 电商平台名称
        /// </summary>
        public string ebpName { get; set; }

        /// <summary>
        /// 电商平台代码
        /// </summary>
        public string ebpCode { get; set; }

        /// <summary>
        /// 是否代监管支付，抖音全球购固定2
        /// </summary>
        public int isSupervise { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 订购人证件类型，固定传1 身份证
        /// </summary>
        public string buyerIdType { get; set; }

        /// <summary>
        /// 电商平台国检备案号
        /// </summary>
        public string inspectionEcpCode { get; set; }

        /// <summary>
        /// 电商平台国检备案名称
        /// </summary>
        public string inspectionEcpName { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public double freight { get; set; }

        /// <summary>
        /// 税费
        /// </summary>
        public double taxTotal { get; set; }

        /// <summary>
        /// 优惠减免金额
        /// </summary>
        public double discount { get; set; }

        /// <summary>
        /// 收货人姓名
        /// </summary>
        public string consName { get; set; }

        /// <summary>
        /// 商品货款
        /// </summary>
        public double orderSum { get; set; }

        /// <summary>
        /// 商品信息列表
        /// </summary>
        public List<ApiClearanceSkuParam> apiClearanceSkuInfoList { get; set; }

        /// <summary>
        /// 订购人证件号码
        /// </summary>
        public string buyerIdNumber { get; set; }

        /// <summary>
        /// 保费
        /// </summary>
        public double insuredFee { get; set; }

        /// <summary>
        /// 币制（CNY）
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 支付企业名称（京东）
        /// </summary>
        public string payName { get; set; }

        /// <summary>
        /// 直邮发货地
        /// </summary>
        public string delivery { get; set; }

        /// <summary>
        /// 订购人注册账号 (平台用户账号)
        /// </summary>
        public string buyerRegNo { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string consPhone { get; set; }

        /// <summary>
        /// orderCreateTime（2021-04-29 10:11:11）
        /// </summary>
        public string orderCreateTime { get; set; }

        /// <summary>
        /// 订单实际支付金额
        /// </summary>
        public double shouldPay { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string consAddress { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string discountNote { get; set; }

        /// <summary>
        /// 订购人姓名
        /// </summary>
        public string buyerName { get; set; }

        /// <summary>
        /// 支付交易编号
        /// </summary>
        public string paymentNo { get; set; }

        /// <summary>
        /// 商家订单号
        /// </summary>
        public string outTradeId { get; set; }

        /// <summary>
        /// 订购人电话
        /// </summary>
        public string buyerPhone { get; set; }

        /// <summary>
        /// 支付企业编码
        /// </summary>
        public string payCode { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string payMethod { get; set; }
    }

    /// <summary>
    /// 业务参数
    /// </summary>
    public class ApiClearanceSkuParam
    {
        /// <summary>
        /// 商品税额
        /// </summary>
        public double totalTax { get; set; }

        /// <summary>
        /// 商品申报总价
        /// </summary>
        public double totalPrice { get; set; }

        /// <summary>
        /// 商品申报单价
        /// </summary>
        public double price { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int num { get; set; }

        /// <summary>
        /// 商品币制（CNY）
        /// </summary>
        public string skuCurrency { get; set; }

        /// <summary>
        /// 商品SKU编号
        /// </summary>
        public long skuId { get; set; }
    }

    /// <summary>
    /// 申请清关接口 回参
    /// </summary>
    public class CPT_ApplyClearanceResponse
    {
        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 商家订单号
        /// </summary>
        public string outTradeId { get; set; }
    }
}
