package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 14:51
 * @desc : 文件描述
 */
public class InvoicePYTNotifyResponse {
    public  InvoicePYTNotifyResponse(){}
    public InvoicePYTNotifyResponse(String code,String message){
        this.code = code;
        this.message=message;
    }

    @JsonProperty("message")
    public String message;

    @JsonProperty("code")
    public String code;
}
