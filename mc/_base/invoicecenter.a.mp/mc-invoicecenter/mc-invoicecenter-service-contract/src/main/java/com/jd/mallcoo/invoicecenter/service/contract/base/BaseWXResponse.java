package com.jd.mallcoo.invoicecenter.service.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 17:21
 * @desc : 文件描述
 */
public class BaseWXResponse {

    @JsonProperty(value = "errcode",required = false)
    public Integer errcode;

    @JsonProperty(value = "errmsg",required = false)
    public String errmsg;
}
