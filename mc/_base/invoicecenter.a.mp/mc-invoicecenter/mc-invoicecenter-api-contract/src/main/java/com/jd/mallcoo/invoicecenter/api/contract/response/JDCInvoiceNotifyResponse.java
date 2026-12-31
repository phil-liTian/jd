package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 14:18
 * @desc : 文件描述
 */
public class JDCInvoiceNotifyResponse {

    public JDCInvoiceNotifyResponse(String errCode,String message)
    {
        this.errorCode = errCode;
        this.message = message;
    }

    public JDCInvoiceNotifyResponse(String errCode,String message,boolean success)
    {
        this.errorCode = errCode;
        this.message = message;
        this.success = success;
    }

    /**
     * 消息
     */
    @JsonProperty("message")
    public String message;

    /**
     * 错误代码
     */
    @JsonProperty("errorCode")
    public String errorCode;

    /**
     * 是否成功
     */
    @JsonProperty("success")
    public boolean success;
}
