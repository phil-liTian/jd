package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:44
 * @desc : 文件描述
 */
public class UserWxAuthRequest extends BaseMallIdRequest {

    @JsonProperty("UID")
    public long uid;

    @JsonProperty("InvoiceOrderNo")
    public String invoiceOrderNo;

    @JsonProperty("ReturnUrl")
    public String returnUrl;

    @JsonProperty("Source")
    public String source = "web";
}
