package com.jd.mallcoo.mp.common.client.paycenter.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class ManualRefundOrderRequest {

    @JsonProperty("MallId")
    private Long mallId;


}
