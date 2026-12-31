package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:56
 * @desc : 文件描述
 */
public class TaygCreateInvoiceResponse {
    @JsonProperty("returnCode")
    public String returnCode;
    @JsonProperty("returnMessage")
    public String returnMessage;
}
