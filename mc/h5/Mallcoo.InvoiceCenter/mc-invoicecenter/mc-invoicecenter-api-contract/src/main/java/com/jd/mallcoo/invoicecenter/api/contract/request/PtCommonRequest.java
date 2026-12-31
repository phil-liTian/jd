package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 10:28
 * @desc : 文件描述
 */
public class PtCommonRequest {
    /**
     * 平台编码
     */
    @JsonProperty("platformCode")
    public String platformCode;

    /**
     * 加密类型
     */
    @JsonProperty("signType")
    public String signType;

    /**
     * 签名串
     */
    @JsonProperty("sign")
    public String sign;

    public String format;
    public String timestamp;
    public String version;

    /**
     * 流水号
     */
    @JsonProperty("serialNo")
    public String serialNo;

    /**
     * 业务报文内容
     */
    @JsonProperty("content")
    public String content;
}
