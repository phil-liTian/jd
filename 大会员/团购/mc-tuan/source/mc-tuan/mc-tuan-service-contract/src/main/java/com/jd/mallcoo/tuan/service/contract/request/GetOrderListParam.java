package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 查询商场团购订单入参
 */
@Data
public class GetOrderListParam {

    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场Id")
    private Long mallID;

    /**
     * 主数据Id
     */
    @JsonProperty("MainID")
    @Schema(description = "主数据Id")
    private String mainID;

    /**
     * 订单号
     */
    @JsonProperty("OrderID")
    @Schema(description = "订单号")
    private String orderID;

    /**
     * 订单号
     */
    @JsonProperty("OrderItemID")
    @Schema(description = "订单号")
    private String orderItemID;

    /**
     * 查询数量
     */
    @JsonProperty("Count")
    @Schema(description = "查询数量")
    private Integer count = 20;

    /**
     * 最后一次返回的ID
     */
    @JsonProperty("PreviousID")
    @Schema(description = "最后一次返回的ID")
    private String previousID;

    /**
     * 支付开始时间
     */
    @JsonProperty("PayStartTime")
    @Schema(description = "支付开始时间")
    private LocalDateTime payStartTime;

    /**
     * 支付结束时间
     */
    @JsonProperty("PayEndTime")
    @Schema(description = "支付结束时间")
    private LocalDateTime payEndTime;

    /**
     * 团购ID
     */
    @JsonProperty("TuanID")
    @Schema(description = "团购ID")
    private Long tuanID;
}
