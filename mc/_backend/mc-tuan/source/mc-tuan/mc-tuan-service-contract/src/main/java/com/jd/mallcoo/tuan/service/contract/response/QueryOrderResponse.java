package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.QueryOrderDetail;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

@Data
public class QueryOrderResponse {

    /**
     * 订单号
     */
    @JsonProperty("OrderId")
    @Schema(description = "订单号")
    private String orderId;

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 团购ID
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购ID")
    private Long tuanId;

    /**
     * 团购名称
     */
    @JsonProperty("TuanName")
    @Schema(description = "团购名称")
    private String tuanName;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    @Schema(description = "团购类型")
    private Integer tuanType;

    /**
     * 支付现金
     */
    @JsonProperty("PayCash")
    @Schema(description = "支付现金")
    private BigDecimal payCash;

    /**
     * 使用的积分
     */
    @JsonProperty("UsedScore")
    @Schema(description = "使用的积分")
    private Long usedScore;

    /**
     * 订单详情数据
     */
    @JsonProperty("OrderDetailList")
    @Schema(description = "订单详情数据")
    private List<QueryOrderDetail> orderDetailList;
}
