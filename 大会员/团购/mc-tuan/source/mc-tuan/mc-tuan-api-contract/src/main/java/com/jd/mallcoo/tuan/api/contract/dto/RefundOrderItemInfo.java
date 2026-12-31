package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class RefundOrderItemInfo {

    /**
     * 券码
     */
    @JsonProperty("ID")
    @Schema(description = "券码")
    private String id;

    /**
     * 订单详情现金
     */
    @JsonProperty("ItemCash")
    @Schema(description = "订单详情现金")
    private BigDecimal itemCash;

    /**
     * 订单详情积分
     */
    @JsonProperty("ItemScore")
    @Schema(description = "订单详情积分")
    private BigDecimal itemScore;
}
