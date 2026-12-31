package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:05
 * @desc : 文件描述
 */
public class QueryInvoiceStatusRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    public long MallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    public long UID;

    /**
     * 发票中心订单号
     */
    @JsonProperty("InvoiceOrderNo")
    public String InvoiceOrderNo;

}
