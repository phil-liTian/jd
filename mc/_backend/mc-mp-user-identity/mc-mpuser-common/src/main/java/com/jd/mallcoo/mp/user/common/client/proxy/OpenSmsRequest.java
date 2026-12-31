package com.jd.mallcoo.mp.user.common.client.proxy;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class OpenSmsRequest {

    @JSONField(name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    @JSONField(name = "Content")
    @JsonProperty("Content")
    private String content;
}
