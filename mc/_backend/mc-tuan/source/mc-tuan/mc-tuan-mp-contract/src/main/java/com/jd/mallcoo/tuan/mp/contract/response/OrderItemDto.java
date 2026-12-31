package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Schema(description = "订单详情DTO")
public class OrderItemDto {

    @Schema(description = "主键")
    @JsonProperty("ID")
    private String id;

    @Schema(description = "订单号")
    @JsonProperty("OrderId")
    private String orderId;

    @Schema(description = "第三方支付单号")
    @JsonProperty("OrderPayNumber")
    private String orderPayNumber;

    @Schema(description = "支付渠道")
    @JsonProperty("PayChannel")
    private int payChannel;

    @Schema(description = "可退款时间")
    @JsonProperty("RefundAvailableTime")
    private LocalDateTime refundAvailableTime;

    @Schema(description = "订单详情排序")
    @JsonProperty("Sort")
    private int sort;

    @Schema(description = "退款单号")
    @JsonProperty("RefundOrderId")
    private String refundOrderId;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "团购版本")
    @JsonProperty("TuanVersion")
    private int tuanVersion;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "是否可退款")
    @JsonProperty("CanRefund")
    private boolean canRefund;

    @Schema(description = "订单详情现金")
    @JsonProperty("ItemCash")
    private BigDecimal itemCash;

    @Schema(description = "订单详情积分")
    @JsonProperty("ItemScore")
    private BigDecimal itemScore;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "买家Id")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "买家名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "买家手机")
    @JsonProperty("UserMobile")
    private String userMobile;

    @Schema(description = "订单状态")
    @JsonProperty("OrderStatus")
    private Integer orderStatus;

    @Schema(description = "订单退款状态")
    @JsonProperty("RefundStatus")
    private Integer refundStatus;

    @Schema(description = "资金支付状态")
    @JsonProperty("CashPayStatus")
    private Integer cashPayStatus;

    @Schema(description = "资金退款状态")
    @JsonProperty("CashRefundStatus")
    private Integer cashRefundStatus;

    @Schema(description = "卡券状态")
    @JsonProperty("CouponStatus")
    private Integer couponStatus;

    @Schema(description = "积分使用状态")
    @JsonProperty("ScoreStatus")
    private Integer scoreStatus;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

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

    @Schema(description = "版本号")
    @JsonProperty("Version")
    private int version;

    @Schema(description = "数据源")
    @JsonProperty("DataSource")
    private Integer dataSource;

    /**
     * 填充团购信息
     */
    public void populateTuanInfo(TuanOfferDto tuan) {
        this.tuanId = tuan.getId();
        this.canRefund = tuan.getCanRefund();
        this.tuanName = tuan.getName();
        this.tuanVersion = tuan.getVersion();
    }

    /**
     * 填充订单信息
     */
    public void populateOrderInfo(OrderDto order) {
        this.orderId = order.getId();
        this.payChannel = order.getPayChannel();
        this.mallId = order.getMallId();
        this.userId = order.getUserId();
        this.userName = order.getUserName();
        this.userMobile = order.getUserMobile();
        this.dataSource = order.getDataSource();
        this.nickName = order.getNickName();
        this.createTime = order.getCreateTime();
        this.expireTime = order.getExpireTime();
    }

    /**
     * 生成ID
     */
    public void generateId() {
        this.id = orderId + sort;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getOrderPayNumber() {
        return orderPayNumber;
    }

    public void setOrderPayNumber(String orderPayNumber) {
        this.orderPayNumber = orderPayNumber;
    }

    public int getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(int payChannel) {
        this.payChannel = payChannel;
    }

    public LocalDateTime getRefundAvailableTime() {
        return refundAvailableTime;
    }

    public void setRefundAvailableTime(LocalDateTime refundAvailableTime) {
        this.refundAvailableTime = refundAvailableTime;
    }

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public String getRefundOrderId() {
        return refundOrderId;
    }

    public void setRefundOrderId(String refundOrderId) {
        this.refundOrderId = refundOrderId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public int getTuanVersion() {
        return tuanVersion;
    }

    public void setTuanVersion(int tuanVersion) {
        this.tuanVersion = tuanVersion;
    }

    public String getTuanName() {
        return tuanName;
    }

    public void setTuanName(String tuanName) {
        this.tuanName = tuanName;
    }

    public boolean isCanRefund() {
        return canRefund;
    }

    public void setCanRefund(boolean canRefund) {
        this.canRefund = canRefund;
    }

    public BigDecimal getItemCash() {
        return itemCash;
    }

    public void setItemCash(BigDecimal itemCash) {
        this.itemCash = itemCash;
    }

    public BigDecimal getItemScore() {
        return itemScore;
    }

    public void setItemScore(BigDecimal itemScore) {
        this.itemScore = itemScore;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        this.refundStatus = refundStatus;
    }

    public Integer getCashPayStatus() {
        return cashPayStatus;
    }

    public void setCashPayStatus(Integer cashPayStatus) {
        this.cashPayStatus = cashPayStatus;
    }

    public Integer getCashRefundStatus() {
        return cashRefundStatus;
    }

    public void setCashRefundStatus(Integer cashRefundStatus) {
        this.cashRefundStatus = cashRefundStatus;
    }

    public Integer getCouponStatus() {
        return couponStatus;
    }

    public void setCouponStatus(Integer couponStatus) {
        this.couponStatus = couponStatus;
    }

    public Integer getScoreStatus() {
        return scoreStatus;
    }

    public void setScoreStatus(Integer scoreStatus) {
        this.scoreStatus = scoreStatus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUserCancelTime() {
        return userCancelTime;
    }

    public void setUserCancelTime(LocalDateTime userCancelTime) {
        this.userCancelTime = userCancelTime;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public LocalDateTime getDeliveryTime() {
        return deliveryTime;
    }

    public void setDeliveryTime(LocalDateTime deliveryTime) {
        this.deliveryTime = deliveryTime;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }
}