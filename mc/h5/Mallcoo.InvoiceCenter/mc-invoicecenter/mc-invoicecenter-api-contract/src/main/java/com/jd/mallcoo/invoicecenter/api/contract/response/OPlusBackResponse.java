package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/1/4 10:48
 * @desc : O+接口通知返回
 */
public class OPlusBackResponse {
    @JsonProperty("code")
    public String code;
    @JsonProperty("msg")
    public String msg;
}
