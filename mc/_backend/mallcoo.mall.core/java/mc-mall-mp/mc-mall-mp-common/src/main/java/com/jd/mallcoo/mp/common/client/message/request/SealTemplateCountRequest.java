package com.jd.mallcoo.mp.common.client.message.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class SealTemplateCountRequest {

    @JsonProperty("MallId")
    private Long mallId;


}
