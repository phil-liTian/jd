package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.TaxInfoModel;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:11
 * @desc : 文件描述
 */
public class OpenInvoiceRequest extends BaseMallIdRequest {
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

    /**
     * 发票类型
     */
    @JsonProperty("InvoiceType")
    public int InvoiceType;

    /**
     * 购方纳税人信息
     */
    @JsonProperty("Purchaser")
    public TaxInfoModel Purchaser;

    /**
     * 默认电子普票
     */
    @JsonProperty("InvoicingType")
    public Integer InvoicingType = 1;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    public String Email;
}
