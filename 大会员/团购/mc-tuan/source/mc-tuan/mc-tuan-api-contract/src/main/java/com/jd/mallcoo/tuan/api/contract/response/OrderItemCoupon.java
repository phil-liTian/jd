package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.CouponDetail;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 订单项卡券信息
 */
@Data
public class OrderItemCoupon {
    /**
     * 订单项ID
     */
    @Schema(description = "订单项ID")
    @JsonProperty("OrderItemId")
    private String orderItemId;

    /**
     * 卡券列表
     */
    @Schema(description = "卡券列表")
    @JsonProperty("List")
    private List<CouponDetail> list;
}
