package com.jd.mallcoo.invoicecenter.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 10:43
 * @desc : 文件描述
 */
public class BaseAliAPIResponse {

    /**
     * 结果编码，1为成功
      */
    @JsonProperty("m")
    public int Code;

    /**
     * 支付宝接口响应的原始内容
      */
    @JsonProperty("body")
    public String Body;

    /**
     * 支付宝接口请求的原始内容
      */
    @JsonProperty("originPost")
    public String OriginPost;
    /**
     * ali接口结果编码，10000为成功
     */
    @JsonProperty("am")
    public int AliCode;
}
