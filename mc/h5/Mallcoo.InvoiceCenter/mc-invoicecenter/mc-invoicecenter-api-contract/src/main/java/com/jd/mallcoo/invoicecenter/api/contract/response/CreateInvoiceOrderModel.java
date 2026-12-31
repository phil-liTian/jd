package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:47
 * @desc : 文件描述
 */
public class CreateInvoiceOrderModel {
    /**
     * 发票中心订单号
     */
    @JsonProperty("InvoiceOrderNo")
    public String invoiceOrderNo;

    /**
     * 业务订单号
     */
    @JsonProperty("BusinessOrderNo")
    public String businessOrderNo;

    /**
     * 跳转地址
     */
    @JsonProperty("ReturnUrl")
    public String returnUrl;

    /**
     * 状态 1:预下单成功 2:开票中 3:开票成功
     */
    @JsonProperty("InvoiceStatus")
    public Integer invoiceStatus;
}
