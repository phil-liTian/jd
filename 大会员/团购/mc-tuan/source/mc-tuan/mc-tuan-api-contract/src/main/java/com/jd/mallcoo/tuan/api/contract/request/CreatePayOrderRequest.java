package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class CreatePayOrderRequest {
    /**
     * 订单号
     */
    @JsonProperty("Id")
    private String id;

    /**
     * 是否启用https
     */
    @JsonProperty("SSL")
    private boolean ssl;

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    private long mallId;
}
