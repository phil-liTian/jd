package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 13:54
 * @desc : 文件描述
 */
public class PTInvoiceNotifyModel {
    @JsonProperty("issuccess")
    public boolean issuccess;

    @JsonProperty("msg")
    public String msg;

    @JsonProperty("content")
    public PTInvoiceNotifyDetail content;

    @JsonProperty("res")
    public PTRegisterNotifyResult res;

    public static  class PTInvoiceNotifyDetail{
        /**
         * 纳税人识别号
         */
        @JsonProperty("taxpayerNum")
        public String taxpayerNum;

        /**
         * invoiceReqSerialNo
         */
        @JsonProperty("invoiceReqSerialNo")
        public String invoiceReqSerialNo;

        /**
         * 发票代码
         */
        @JsonProperty("invoiceCode")
        public String invoiceCode;

        /**
         * 发票号码
         */
        @JsonProperty("invoiceNo")
        public String invoiceNo;

        /**
         * 开票日期
         */
        @JsonProperty("invoiceDate")
        public String invoiceDate;

        /**
         * 1 蓝票 2:红票
         */
        @JsonProperty("invoiceType")
        public String invoiceType;

        @JsonProperty("invoicePdf")
        public String invoicePdf;

        @JsonProperty("downloadUrl")
        public String downloadUrl;

        @JsonProperty("code")
        public String code;
    }
}
