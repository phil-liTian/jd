package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class QueryOrderDetail {

    /**
     * 订单子项Id
     */
    @JsonProperty("OrderDetailId")
    @Schema(description = "订单子项Id")
    private String orderDetailId;
}
