package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 礼品订单DTO
 */
@Data
@Schema(description = "礼品订单信息")
public class GiftOrderDto {

    /**
     * 订单ID
     */
    @JsonProperty("OrderID")
    @Schema(description = "订单ID")
    private Long orderID;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 礼品ID
     */
    @JsonProperty("GiftID")
    @Schema(description = "礼品ID")
    private Long giftID;

    /**
     * 礼品名称
     */
    @JsonProperty("GiftName")
    @Schema(description = "礼品名称")
    private String giftName;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    /**
     * 兑换数量
     */
    @JsonProperty("Quantity")
    @Schema(description = "兑换数量")
    private Integer quantity;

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
     * 订单状态
     */
    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer status;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    @Schema(description = "状态名称")
    private String statusName;

    /**
     * 收货人
     */
    @JsonProperty("ReceiverName")
    @Schema(description = "收货人")
    private String receiverName;

    /**
     * 收货电话
     */
    @JsonProperty("ReceiverPhone")
    @Schema(description = "收货电话")
    private String receiverPhone;

    /**
     * 收货地址
     */
    @JsonProperty("ReceiverAddress")
    @Schema(description = "收货地址")
    private String receiverAddress;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
}
