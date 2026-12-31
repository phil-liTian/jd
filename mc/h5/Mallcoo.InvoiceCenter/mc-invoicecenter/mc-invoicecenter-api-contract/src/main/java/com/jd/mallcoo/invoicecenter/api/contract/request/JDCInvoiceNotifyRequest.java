package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 14:12
 * @desc : 文件描述
 */
public class JDCInvoiceNotifyRequest {

    /**
     * 业务编码，开票回调是INVOICE.OPEN，作废回调是INVOICE.CANCEL，红冲回调是INVOICE.RED
     */
    @JsonProperty("interfaceCode")
    public String interfaceCode;

    /**
     * 0-成功 9999-失败
     */
    @JsonProperty("returnCode")
    public String returnCode;

    /**
     * 开票失败原因，成功返回 success
     */
    @JsonProperty("returnMsg")
    public String returnMsg;

    /**
     * 需要把data里面的base64字符串解密
     */
    @JsonProperty("data")
    public String data;

    public static class  JDCInvoiceDetail{
        /**
         * 废止原因
         */
        @JsonProperty("abolishReason")
        public String abolishReason;

        /**
         * 批次
         */
        @JsonProperty("batch")
        public String batch;

        /**
         * 发票号码
         */
        @JsonProperty("billNo")
        public String billNo;

        /**
         * 购买方地址和电话
         */
        @JsonProperty("buyerAddressAndTel")
        public String buyerAddressAndTel;

        /**
         * 购买方银行和账号
         */
        @JsonProperty("buyerBankAndAccount")
        public String buyerBankAndAccount;

        /**
         * 购买方名称
         */
        @JsonProperty("buyerName")
        public String buyerName;

        /**
         * 购买方属性
         */
        @JsonProperty("buyerProperty")
        public Double buyerProperty;

        /**
         * 购买方收件人邮箱
         */
        @JsonProperty("buyerRecipientMail")
        public String buyerRecipientMail;

        /**
         * 购买方收件人电话
         */
        @JsonProperty("buyerRecipientPhone")
        public String buyerRecipientPhone;

        /**
         * 购买方纳税人识别号
         */
        @JsonProperty("buyerTaxpayerId")
        public String buyerTaxpayerId;

        /**
         * 取消人
         */
        @JsonProperty("canceler")
        public String canceler;

        /**
         * 抵扣金额
         */
        @JsonProperty("deduction")
        public Double deduction;

        /**
         * 设备号
         */
        @JsonProperty("deviceNo")
        public String deviceNo;

        /**
         * 开票人
         */
        @JsonProperty("drawer")
        public String drawer;

        /**
         * 收款人
         */
        @JsonProperty("payee")
        public String payee;

        /**
         * 复核人
         */
        @JsonProperty("reviewer")
        public String reviewer;

        /**
         * 含税金额
         */
        @JsonProperty("includeTaxAmount")
        public Double includeTaxAmount;

        /**
         * 总金额
         */
        @JsonProperty("totalAmount")
        public String totalAmount;

        /**
         * 总税额
         */
        @JsonProperty("totalTaxAmount")
        public String totalTaxAmount;

        /**
         * 含税标志
         */
        @JsonProperty("includeTaxFlag")
        public String includeTaxFlag;

        /**
         * 存货标志
         */
        @JsonProperty("inventoryMark")
        public String inventoryMark;

        /**
         * 发票代码
         */
        @JsonProperty("invoiceCode")
        public String invoiceCode;

        /**
         * 发票号码
         */
        @JsonProperty("invoiceNum")
        public String invoiceNum;

        /**
         * 发票状态
         */
        @JsonProperty("invoiceStatus")
        public String invoiceStatus;

        /**
         * 开票日期
         */
        @JsonProperty("invoiceDate")
        public String invoiceDate;

        /**
         * 发票文件URL
         */
        @JsonProperty("invoiceFileUrl")
        public String invoiceFileUrl;

        /**
         * 发票图片URL
         */
        @JsonProperty("invoiceImageUrl")
        public String invoiceImageUrl;

        /**
         * 发票属性
         */
        @JsonProperty("invoiceProperty")
        public Double invoiceProperty;

        /**
         * 发票类型
         */
        @JsonProperty("invoiceType")
        public String invoiceType;

        /**
         * 订单号
         */
        @JsonProperty("orderNo")
        public String orderNo;

        /**
         * 销售方地址和电话
         */
        @JsonProperty("sellerAddressAndTel")
        public String sellerAddressAndTel;

        /**
         * 销售方银行和账号
         */
        @JsonProperty("sellerBankAndAccount")
        public String sellerBankAndAccount;

        /**
         * 销售方名称
         */
        @JsonProperty("sellerName")
        public String sellerName;

        /**
         * 销售方纳税人识别号
         */
        @JsonProperty("sellerTaxpayerId")
        public String sellerTaxpayerId;

        /**
         * 流水号
         */
        @JsonProperty("serialNo")
        public String serialNo;

        /**
         * 系统来源
         */
        @JsonProperty("systemSource")
        public String systemSource;

        /**
         * 征税方式
         */
        @JsonProperty("taxedType")
        public String taxedType;

        /**
         * 终端号
         */
        @JsonProperty("terminalNo")
        public String terminalNo;

        /**
         * 校验码
         */
        @JsonProperty("checkCode")
        public String checkCode;

        /**
         * 税控码
         */
        @JsonProperty("skm")
        public String skm;
    }
}
