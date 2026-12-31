package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 礼品兑换响应
 */
@Data
@Schema(description = "礼品兑换响应")
public class GiftExchangeResponse {

    /**
     * 兑换订单ID
     */
    @JsonProperty("OrderID")
    @Schema(description = "兑换订单ID")
    private Long orderID;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 兑换状态
     */
    @JsonProperty("Status")
    @Schema(description = "兑换状态")
    private Integer status;

    /**
     * 状态描述
     */
    @JsonProperty("StatusName")
    @Schema(description = "状态描述")
    private String statusName;

    /**
     * 消耗积分
     */
    @JsonProperty("TotalBonus")
    @Schema(description = "消耗积分")
    private BigDecimal totalBonus;

    /**
     * 支付金额
     */
    @JsonProperty("TotalPayMoney")
    @Schema(description = "支付金额")
    private BigDecimal totalPayMoney;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 礼品信息
     */
    @JsonProperty("Gift")
    @Schema(description = "礼品信息")
    private GiftDto gift;
}
