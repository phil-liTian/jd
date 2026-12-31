package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:33
 * @desc : 文件描述
 */
public class InvoiceConfigModel {
    /**
     * 邮箱
     */
    @JsonProperty("Email")
    public boolean Email;

    /**
     * 短信
     */
    @JsonProperty("SMS")
    public boolean SMS;

    /**
     * 微信
     */
    @JsonProperty("WeChat")
    public boolean WeChat;

    /**
     * 支付宝
     */
    @JsonProperty("Alipay")
    public boolean Alipay;
}
