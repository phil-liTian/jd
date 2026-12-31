using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    ///  订单创建API  入参
    /// </summary>
    public class CPT_SubmitOrderRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol protocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApiSubmitOrderParam param { get; set; }


        public CPT_SubmitOrderRequest()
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
    /// 订单提交参数
    /// </summary>
    public class ApiSubmitOrderParam
    {
        /// <summary>
        ///渠道订单号，交易唯一标识,传入OrderNo
        /// </summary>
        public string channelOrderId { get; set; }

        /// <summary>
        /// 下单账号
        /// </summary>
        public string pin { get; set; }

        /// <summary>
        /// 商品信息列表
        /// </summary>
        public List<CPT_Product> productList { get; set; }

        /// <summary>
        /// 商品总金额，单位：元（不包含运费）
        /// </summary>
        public double orderFee { get; set; }

        /// <summary>
        /// 运费金额 单位：元
        /// </summary>
        public double freightFee { get; set; }

        /// <summary>
        /// 收货地址信息
        /// </summary>
        public Address address { get; set; }

        /// <summary>
        /// 收货人信息
        /// </summary>
        public CPT_Receiver receiver { get; set; }

        /// <summary>
        /// 支付方式。固定传2：在线支付
        /// </summary>
        public int paymentType { get; set; }

        /// <summary>
        /// 配送方式。1：京东配送 2：京配转三方配送 3：第三方配送 4：普通快递配送
        /// </summary>
        public int shipmentType { get; set; }

        /// <summary>
        /// 订单来源。 JD：京东，DD：当当，PP：拍拍，QQ：QQ网购，SN：苏宁，GM：国美，WPH：唯品会，1688：阿里巴巴，POS：POS门店，TB：淘宝，TM：天猫，KS：快手，OTHER：其他
        /// </summary>
        public string channelOrderSource { get; set; }

        /// <summary>
        /// 物品类型。固定传1
        /// </summary>
        public int sendGoods { get; set; }

        /// <summary>
        /// 发票信息
        /// </summary>
        public CPT_Invoice invoice { get; set; }

        /// <summary>
        /// 用户IP地址 127.0.0.1
        /// </summary>
        public string userIp { get; set; }

        /// <summary>
        /// 订单是否加密，0为未加密，1为加密，默认为0
        /// </summary>
        public int encryptedOrder { get; set; }

        /// <summary>
        /// 三方平台订单信息，渠道需要传入三方平台订单信息时，必填
        /// </summary>
        public CPT_OutPlatformOrderInfo outPlatformOrderInfo { get; set; }

        /// <summary>
        /// 平台结算，渠道配置如无模式，不能传入
        /// </summary>
        //public PlatformSettle platformSettle { get; set; }
    }

    /// <summary>
    /// 发票信息
    /// </summary>
    public class CPT_Invoice
    {
        /// <summary>
        /// 发票类型。2：增票，3：电子票 （如果选择开票此项必传）
        /// </summary>
        public int invoiceType { get; set; }

        /// <summary>
        /// 增值税发票信息（如果选择的是增值税发票，此项必传，否则不能传入）
        /// </summary>
        public CPT_VATInvoice vatInvoice { get; set; }

        /// <summary>
        /// 电子发票信息（如果选择的是电子票，此项必传）
        /// </summary>
        public CPT_ElectronicInvoice electronicInvoice { get; set; }
    }

    /// <summary>
    /// 增值税发票信息（如果选择的是增值税发票，此项必传，否则不能传入）
    /// </summary>
    public class CPT_VATInvoice
    {
        /// <summary>
        /// 增票资质公司名称
        /// </summary>
        public string companyName { get; set; }

        /// <summary>
        /// 增票资质公司纳税人标识号
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 增票资质公司注册地址
        /// </summary>
        public string regAddr { get; set; }

        /// <summary>
        /// 增票资质公司注册电话
        /// </summary>
        public string regPhone { get; set; }

        /// <summary>
        /// 增票资质公司注册银行
        /// </summary>
        public string regBank { get; set; }

        /// <summary>
        /// 增票资质公司注册银行帐号
        /// </summary>
        public string regBankAccount { get; set; }

        /// <summary>
        /// 增票邮寄收件人姓名
        /// </summary>
        public string consigneeName { get; set; }

        /// <summary>
        /// 增票邮寄收件人电话
        /// </summary>
        public string consigneeMobile { get; set; }

        /// <summary>
        /// 增票邮寄地址
        /// </summary>
        public CPT_VatAddress vatAddress { get; set; }


    }

    /// <summary>
    /// 增票邮寄地址
    /// </summary>
    public class CPT_VatAddress
    {
        public int vatProvinceId { get; set; }

        public int vatCityId { get; set; }

        public int vatCountyId { get; set; }

        public int vatTownId { get; set; }

        /// <summary>
        /// 详细全地址信息，必须传入
        /// </summary>
        public string vatFullAddress { get; set; }

        public CPT_VatAddress()
        {
            this.vatProvinceId = 0;
            this.vatCityId = 0;
            this.vatCountyId = 0;
            this.vatTownId = 0;
        }
    }

    /// <summary>
    /// 电子发票信息（如果选择的是电子票，此项必传）
    /// </summary>
    public class CPT_ElectronicInvoice
    {
        /// <summary>
        /// 发票抬头 。 4：个人 5：公司
        /// </summary>
        public int selectedInvoiceTitle { get; set; }

        /// <summary>
        /// 公司名称（如果发票抬头为：公司则此项必传）
        /// </summary>
        public string electCompanyName { get; set; }

        /// <summary>
        /// 纳税人识别号（如果发票抬头为：公司则此项必传）
        /// </summary>
        public string electCode { get; set; }

        /// <summary>
        /// 联系邮箱（可用于发票信息的接收）
        /// </summary>

        public string invoiceConsigneeEmail { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string invoiceConsigneePhone { get; set; }
    }

    /// <summary>
    /// 收货人信息
    /// </summary>
    public class CPT_Receiver
    {
        /// <summary>
        /// 收货人信息
        /// </summary>
        public string receiverName { get; set; }

        /// <summary>
        /// 收货人手机号
        /// </summary>
        public string receiverMobile { get; set; }

        /// <summary>
        /// 收货人邮箱
        /// </summary>
        public string receiverEmail { get; set; }

        /// <summary>
        /// 收货地邮政编码
        /// </summary>
        public string zipCode { get; set; }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class CPT_Product
    {
        /// <summary>
        /// 商品信息
        /// </summary>
        public CPT_OrderSku mainSku { get; set; }
    }

    /// <summary>
    /// 订单创建API  回参
    /// </summary>
    public class CPT_SubmitOrderResponse
    {
        /// <summary>
        /// 渠道订单号，交易唯一标识（同入参）
        /// </summary>
        public string channelOrderId { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 订单对应的渠道id，同入参
        /// </summary>
        public long channelId { get; set; }

        /// <summary>
        /// 扩展属性
        /// </summary>
        public ExtendInfo extendInfo { get; set; }
    }

    /// <summary>
    /// 扩展属性
    /// </summary>
    public class ExtendInfo
    {

        /// <summary>
        /// 重复提交返回码（返回0001代表重复下单）
        /// </summary>
        public string code { get; set; }
    }


    public class CPT_OutPlatformOrderInfo
    {
        /// <summary>
        /// 三方平台父单号，渠道需要传入三方平台订单信息时，必填
        /// </summary>
        public string outPlatformParentOrderId { get; set; }

        /// <summary>
        /// 三方平台子单，多个子单号，英文逗号分隔，渠道需要传入三方平台订单信息时，必填
        /// </summary>
        public string outPlatformOrderId { get; set; }

        /// <summary>
        /// 三方平台订单创建时间（父单），渠道需要传入三方平台订单信息时，必填
        /// </summary>
        public string outPlatformCreateTime { get; set; }

        /// <summary>
        /// 三方平台订单支付时间（父单），渠道需要传入三方平台订单信息时，必填
        /// </summary>
        public string outPlatformPayTime { get; set; }

        /// <summary>
        /// 三方平台订单店铺id
        /// </summary>
        public string outPlatformShopId { get; set; }

        /// <summary>
        /// 三方平台oaId，来源：三方渠道
        /// </summary>
        public string oaId { get; set; }

        /// <summary>
        /// 三方平台店铺英文名称
        /// </summary>
        public string outPlatformShopNameEn { get; set; }

        /// <summary>
        /// 三方平台店铺中文名称
        /// </summary>
        public string outPlatformShopNameCn { get; set; }
    }
}
