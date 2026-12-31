package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.OrderDetailModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 订单详情响应
 */
@Data
public class OrderDetailResponse {

    @JsonProperty("Order")
    @Schema(description = "订单详情")
    private OrderDetailModel order;
}
