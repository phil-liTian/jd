package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 14:18
 * @desc : 文件描述
 */
public class OpenInvoiceNotifyRequest {
    @JsonProperty("invguid")
    public String invguid;

    @JsonProperty("orderNo")
    public String orderNo;

    @JsonProperty("kprId")
    public String kprId;

    @JsonProperty("status")
    public String status;

    @JsonProperty("reson")
    public String reson;

    @JsonProperty("fpdm")
    public String fpdm;

    @JsonProperty("fphm")
    public String fphm;

    @JsonProperty("url")
    public String url;

    @JsonProperty("pdfUrl")
    public String pdfUrl;

    @JsonProperty("fileType")
    public Integer fileType;
}
