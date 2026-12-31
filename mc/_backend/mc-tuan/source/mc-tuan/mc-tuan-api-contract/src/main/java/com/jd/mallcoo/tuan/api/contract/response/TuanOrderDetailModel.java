package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.databind.PropertyNamingStrategies;
import com.fasterxml.jackson.databind.annotation.JsonNaming;
import com.jd.mallcoo.tuan.api.contract.dto.OrderDto;
import com.jd.mallcoo.tuan.api.contract.dto.OrderItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@JsonNaming(PropertyNamingStrategies.UpperCamelCaseStrategy.class)
public class TuanOrderDetailModel {
    /**
     * 订单
     */
    @Schema(description = "订单")
    private OrderDto order;

    /**
     * 订单详情集合
     */
    @Schema(description = "订单详情集合")
    private List<OrderItemDto> orders;
}
