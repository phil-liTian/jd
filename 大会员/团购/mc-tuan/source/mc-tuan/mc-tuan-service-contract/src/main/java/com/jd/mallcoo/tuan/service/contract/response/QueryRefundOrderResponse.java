package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 查询单个退款单所对应的子单信息
 */
@Data
public class QueryRefundOrderResponse {

    /**
     * 团购Id
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购Id")
    private Long tuanId;

    /**
     * 退款现金
     */
    @JsonProperty("Cash")
    @Schema(description = "退款现金")
    private BigDecimal cash;

    /**
     * 退回积分
     */
    @JsonProperty("Score")
    @Schema(description = "退回积分")
    private BigDecimal score;

    /**
     * 退款子单数据
     */
    @JsonProperty("RefundOrderItemList")
    @Schema(description = "退款子单数据")
    private List<RefundOrderItemEntity> refundOrderItemList;
}
