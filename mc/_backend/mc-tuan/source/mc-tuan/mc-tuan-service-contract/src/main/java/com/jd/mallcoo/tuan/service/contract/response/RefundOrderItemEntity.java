package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class RefundOrderItemEntity {

    /**
     * 支付子单Id
     */
    @JsonProperty("OrderItemId")
    @Schema(description = "支付子单Id")
    private String orderItemId;
}
