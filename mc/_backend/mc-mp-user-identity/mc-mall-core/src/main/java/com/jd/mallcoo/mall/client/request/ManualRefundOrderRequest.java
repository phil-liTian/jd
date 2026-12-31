package com.jd.mallcoo.mall.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class ManualRefundOrderRequest {

    @JsonProperty("MallId")
    private Long mallId;


}
