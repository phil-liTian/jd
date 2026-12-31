package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Data
public class OrderDto extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private String id;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "买家Id")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "买家真实姓名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "买家手机")
    @JsonProperty("UserMobile")
    private String userMobile;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    @Schema(description = "团购大图")
    @JsonProperty("TuanBigImage")
    private String tuanBigImage;

    @Schema(description = "团购小图")
    @JsonProperty("TuanSmallImage")
    private String tuanSmallImage;

    @Schema(description = "团购限购数量")
    @JsonProperty("TuanBuyLimit")
    private int tuanBuyLimit;

    @Schema(description = "团购版本")
    @JsonProperty("TuanVersion")
    private int tuanVersion;

    @Schema(description = "拼单Id")
    @JsonProperty("GroupId")
    private long groupId;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "创建时间戳")
    @JsonProperty("CreateTimestamp")
    private long createTimestamp;

    @Schema(description = "用户取消时间")
    @JsonProperty("UserCancelTime")
    private LocalDateTime userCancelTime;

    @Schema(description = "过期时间")
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    @Schema(description = "支付时间")
    @JsonProperty("PayTime")
    private LocalDateTime payTime;

    @Schema(description = "退款时间")
    @JsonProperty("RefundTime")
    private LocalDateTime refundTime;

    @Schema(description = "发货时间")
    @JsonProperty("DeliveryTime")
    private LocalDateTime deliveryTime;

    @Schema(description = "订单状态")
    @JsonProperty("OrderStatus")
    private Integer orderStatus;

    @Schema(description = "系统退款状态")
    @JsonProperty("SystemRefundStatus")
    private Integer systemRefundStatus;

    @Schema(description = "系统退款单号")
    @JsonProperty("SystemRefundOrderId")
    private String systemRefundOrderId;

    @Schema(description = "资金支付状态")
    @JsonProperty("CashPayStatus")
    private Integer cashPayStatus;

    @Schema(description = "拼单状态")
    @JsonProperty("GroupStatus")
    private Integer groupStatus;

    @Schema(description = "购买商品数量")
    @JsonProperty("BuyCount")
    private int buyCount;

    @Schema(description = "退款商品数量")
    @JsonProperty("ReturnCount")
    private int returnCount;

    @Schema(description = "团购价（单价）")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

    @Schema(description = "总价")
    @JsonProperty("TotalPrice")
    private BigDecimal totalPrice;

    @Schema(description = "支付现金")
    @JsonProperty("PayCash")
    private BigDecimal payCash;

    @Schema(description = "券抵扣金额")
    @JsonProperty("CouponPrice")
    private BigDecimal couponPrice;

    @Schema(description = "积分抵扣金额")
    @JsonProperty("ScorePrice")
    private BigDecimal scorePrice;

    @Schema(description = "积分单价")
    @JsonProperty("ScoreUnitPrice")
    private BigDecimal scoreUnitPrice;

    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    @Schema(description = "使用的券Id")
    @JsonProperty("UsedCouponId")
    private long usedCouponId;

    @Schema(description = "券状态")
    @JsonProperty("CouponStatus")
    private Integer couponStatus;

    @Schema(description = "积分预约Id")
    @JsonProperty("ScoreBookId")
    private String scoreBookId;

    @Schema(description = "使用的积分")
    @JsonProperty("UsedScore")
    private long usedScore;

    @Schema(description = "积分状态")
    @JsonProperty("ScoreStatus")
    private Integer scoreStatus;

    @Schema(description = "第三方支付单号")
    @JsonProperty("PayNumber")
    private String payNumber;

    @Schema(description = "支付渠道")
    @JsonProperty("PayChannel")
    private int payChannel;

    @Schema(description = "可退款时间")
    @JsonProperty("RefundAvailableTime")
    private LocalDateTime refundAvailableTime;

    @Schema(description = "版本号")
    @JsonProperty("Version")
    private int version;

    @Schema(description = "数据源")
    @JsonProperty("DataSource")
    private Integer dataSource;

    @Schema(description = "支付中心支付单是否已创建")
    @JsonProperty("PayOrderCreated")
    private boolean payOrderCreated;

    @Schema(description = "活动Id")
    @JsonProperty("ActivityId")
    private long activityId;

    @Schema(description = "发券状态")
    @JsonProperty("SendCouponStatus")
    private Integer sendCouponStatus;

    @Schema(description = "营销活动信息")
    @JsonProperty("ActivityInfo")
    private String activityInfo;
}