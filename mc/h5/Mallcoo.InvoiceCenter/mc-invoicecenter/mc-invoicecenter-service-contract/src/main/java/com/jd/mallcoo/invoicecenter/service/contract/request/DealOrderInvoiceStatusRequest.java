package com.jd.mallcoo.invoicecenter.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/9/9 17:15
 * @desc : 文件描述
 */
public class DealOrderInvoiceStatusRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    public long MallID;

    /**
     * Platform
     */
    @JsonProperty("Platform")
    public int Platform;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    public String StartTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    public String EndTime;

     /**
     * 原状态
     */
    @JsonProperty("SrcStatus")
    public Integer SrcStatus;

    /**
     * 修改状态
     */
    @JsonProperty("SetStatus")
    public Integer SetStatus;

    /**
     * 发票单号
     */
    @JsonProperty("InvoiceOrderNo")
    public String InvoiceOrderNo;
}
