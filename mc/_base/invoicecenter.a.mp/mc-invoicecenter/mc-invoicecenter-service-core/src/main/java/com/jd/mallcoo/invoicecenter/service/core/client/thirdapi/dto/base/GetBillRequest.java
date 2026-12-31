package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 14:42
 * @desc : 文件描述
 */
public class GetBillRequest extends BaseInvoiceRequest{
    /**
     * 发票代码
     */
    @JsonProperty("fpdm")
    public String fpdm;

    /**
     * 发票号码
     */
    @JsonProperty("fphm")
    public String fphm;

    /**
     * 业务单号
     */
    @JsonProperty("OrderNo")
    public String OrderNo;

    /**
     * 纳税人识别号
     */
    @JsonProperty("Nsrsbh")
    public String Nsrsbh;

    /**
     * 开票ID(开票平台返回)
     */
    @JsonProperty("InvoiceID")
    public String InvoiceID;

    /**
     * 组织机构编码
     */
    @JsonProperty("OrgCode")
    public String OrgCode;
}
