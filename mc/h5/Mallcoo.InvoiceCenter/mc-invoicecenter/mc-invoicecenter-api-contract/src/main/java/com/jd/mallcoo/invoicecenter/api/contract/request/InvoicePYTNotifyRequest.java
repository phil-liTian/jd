package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 14:45
 * @desc : 文件描述
 */
public class InvoicePYTNotifyRequest {
    @JsonProperty("invoiceMain")
    public InvoiceMainModel invoiceMain;

    public static class InvoiceMainModel{
        @JsonProperty("cashierName")
        public String cashierName;

        @JsonProperty("checkCode")
        public String checkCode;

        @JsonProperty("checkerName")
        public String checkerName;

        @JsonProperty("cipherText")
        public String cipherText;

        @JsonProperty("cipherTextTwoCode")
        public String cipherTextTwoCode;

        @JsonProperty("sellerTaxNo")
        public String sellerTaxNo;

        /**
         * 发票代码
         */
        @JsonProperty("invoiceCode")
        public String invoiceCode;

        /**
         * 红蓝标识 1-蓝票 2-红票 3-红冲票
         */
        @JsonProperty("invoiceColor")
        public String invoiceColor;

        /**
         * 红冲=5
         */
        @JsonProperty("redFlag")
        public Integer redFlag;

        @JsonProperty("invoiceFrom")
        public String invoiceFrom;

        /**
         * 发票号码
         */
        @JsonProperty("invoiceNo")
        public String invoiceNo;

        @JsonProperty("invoiceUrl")
        public String invoiceUrl;

        @JsonProperty("invoicerName")
        public String invoicerName;

        /**
         * 开票日期
         */
        @JsonProperty("paperDrewDate")
        public String paperDrewDate;

        @JsonProperty("paymentStatus")
        public String paymentStatus;

        /**
         * pdf路径
         */
        @JsonProperty("pdfPath")
        public String pdfPath;

        /**
         * 业务单号
         */
        @JsonProperty("salesbillNo")
        public String salesbillNo;

        /**
         * 发票状态 1-正常
         */
        @JsonProperty("status")
        public int status;

        @JsonProperty("systemOrig")
        public String systemOrig;

        @JsonProperty("taxRate")
        public String taxRate;

        @JsonProperty("allElectricInvoiceNo")
        public String allElectricInvoiceNo;
    }
}
