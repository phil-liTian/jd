package com.jd.mallcoo.mp.user.common.client.proxy;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class OpenSmsResponse {

    @JSONField(name = "Code")
    @JsonProperty("Code")
    private String code;

    @JSONField(name = "Message")
    @JsonProperty("Message")
    private String message;
}
