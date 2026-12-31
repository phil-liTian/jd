package com.jd.mallcoo.invoicecenter.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 11:21
 * @desc : 微信接口统一响应
 */
public class BaseWeiXinResponse {
    @JsonProperty("errcode")
    public int errcode;
    @JsonProperty("errmsg")
    public String errmsg;
}
