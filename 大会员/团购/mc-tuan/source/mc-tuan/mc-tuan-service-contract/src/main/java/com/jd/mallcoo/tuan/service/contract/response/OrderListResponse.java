package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.OrderListItem;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class OrderListResponse {

    @JsonProperty("Orders")
    @Schema(description = "订单列表")
    private List<OrderListItem> orders;

    /**
     * 分页ID
     */
    @JsonProperty("PreviousID")
    @Schema(description = "分页ID")
    private String previousID;
}
