package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 退款订单请求
 */
@Data
@Schema(description = "退款订单请求")
public class RefundOrderRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;

    /**
     * 订单ID
     */
    @JsonProperty("OrderID")
    @Schema(description = "订单ID")
    private Long orderID;

    /**
     * 订单编号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号")
    private String orderNo;

    /**
     * 后台用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "后台用户ID")
    private Long userID;

    /**
     * 后台用户名称
     */
    @JsonProperty("UserName")
    @Schema(description = "后台用户名称")
    private String userName;

    /**
     * 订单ID集合
     */
    @JsonProperty("OrderIDList")
    @Schema(description = "订单ID集合")
    private List<Long> orderIDList;
}
