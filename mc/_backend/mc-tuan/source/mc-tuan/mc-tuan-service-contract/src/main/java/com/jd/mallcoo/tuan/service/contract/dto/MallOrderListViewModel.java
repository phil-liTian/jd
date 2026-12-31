package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 查询商场返回列表
 */
@Data
public class MallOrderListViewModel {

    /**
     * 子订单编号
     */
    @JsonProperty("ID")
    @Schema(description = "子订单编号")
    private String ID;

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
     * 订单号
     */
    @JsonProperty("OrderID")
    @Schema(description = "订单号")
    private String orderID;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private LocalDateTime payTime;

    /**
     * 手机号
     */
    @JsonProperty("UserMobile")
    @Schema(description = "手机号")
    private String userMobile;

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    /**
     * 用户名
     */
    @JsonProperty("NickName")
    @Schema(description = "用户名")
    private String nickName;

    /**
     * 支付金额
     */
    @JsonProperty("ItemCash")
    @Schema(description = "支付金额")
    private Double itemCash;

    /**
     * 支付积分
     */
    @JsonProperty("ItemScore")
    @Schema(description = "支付积分")
    private Double itemScore;

    /**
     * 订单状态
     */
    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private Integer orderStatus;

    /**
     * 现金支付状态
     */
    @JsonProperty("CashPayStatus")
    @Schema(description = "现金支付状态")
    private Integer cashPayStatus;

    /**
     * 退款单编号
     */
    @JsonProperty("RefundOrderId")
    @Schema(description = "退款单编号")
    private String refundOrderId;

    /**
     * 退款时间
     */
    @JsonProperty("RefundTime")
    @Schema(description = "退款时间")
    private LocalDateTime refundTime;
}
