package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/12/11 12:08
 * @desc : 文件描述
 */
public class OrdersDealRequest {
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
     * 原单发票出票状态
     */
    @JsonProperty("SrcInvoiceStatus")
    public Integer SrcInvoiceStatus;

    /**
     * 原单发票单号
     */
    @JsonProperty("SrcInvoiceOrderNos")
    public List<String> SrcInvoiceOrderNos;
}
