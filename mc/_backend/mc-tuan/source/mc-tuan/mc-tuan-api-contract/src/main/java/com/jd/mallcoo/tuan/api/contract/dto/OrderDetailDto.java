package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import org.springframework.core.annotation.Order;

@Data
public class OrderDetailDto extends OrderDto {
    @Schema(description = "支付单ID")
    @JsonProperty("PayOrderId")
    private String payOrderId;
}
