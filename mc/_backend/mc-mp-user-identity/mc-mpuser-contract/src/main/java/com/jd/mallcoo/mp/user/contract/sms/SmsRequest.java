package com.jd.mallcoo.mp.user.contract.sms;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 15:39
 */
@Data
public class SmsRequest {

    @JsonProperty("MallID")
    private long mallId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 短信内容
     */
    @JsonProperty("Message")
    private String message;

    /**
     * 是否显示异常 0不显示 1显示
     */
    @JsonProperty("e")
    private int e;

    /**
     * Source
     */
    @JsonProperty("Source")
    private String source;

    /**
     * 发送类型0
     */
    @JsonProperty("SmsSendType")
    private int smsSendType;
}
