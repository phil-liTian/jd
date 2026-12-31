package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 14:20
 * @desc : 文件描述
 */
public class OpenInvoiceNotifyResponse {
    public OpenInvoiceNotifyResponse(int code,String msg)
    {
        this.code = code;
        this.message=msg;
    }

    @JsonProperty("code")
    public int code;
    @JsonProperty("message")
    public String message;
}
