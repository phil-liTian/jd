package com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 荟聚 月租车订单
 */
@Document(collection = "HJMonthCardOrder")
public class HJMonthCardOrder extends BaseIDEntity {
    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 套餐名称
     */
    @Field(value = "title")
    private String title;

    /**
     * 第三方规则ID
     */
    @Field(value = "RuleID")
    private String ruleID;

    /**
     * UID
     */
    @Field(value = "UserID")
    private Long userID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 新增记录 会员卡级信息
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * 订单类型
     * 0-V1新建订单
     * 1-V2新建订单
     * 2-续费订单
     */
    @Field("OrderType")
    private Integer orderType = 0;
    
    @Field("CardTypeID")
    private Integer cardTypeID;
    @Field(value = "CardLevel")
    private long cardLevel;
    /**
     * 车牌号
     */
    @Field(value = "PlateNo")
    private String plateNo;

    /**
     * 单次购买时长（天）
     */
    @Field(value = "Day")
    private Integer day;


    /**
     * 套餐金额
     */
    @Field(value = "OrderAmount")
    private String orderAmount;


    /**
     * 生效日期
     */
    @Field(value = "StartDate")
    private LocalDateTime startDate;

    /**
     * 失效日期
     * 23：59：59
     */
    @Field(value = "EndDate")
    private LocalDateTime endDate;


    /**
     * 创建支付单时间
     */
    @Field(value = "CreatePaymentTime")
    private LocalDateTime createPaymentTime;

    /**
     *  支付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     *  支付方式 支付渠道 PayTypeEnum
     */
    @Field(value = "PayChannel")
    private Integer payChannel;

    /**
     *  支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 支付状态 PayStatusEnum
     */
    @Field(value = "PayStatus")
    private Integer payStatus;


    /**
     * 订单状态 CarOrderStatusEnum
     */
    @Field(value = "OrderStatus")
    private Integer orderStatus;


    /**
     * 交易单号 支付单ID
     */
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 支付平台交易号
     */
    @Field(value = "PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /**
     * 支付中心 退款ID
     */
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /**
     *  退款时间
     */
    @Field(value = "RefundTime")
    private LocalDateTime refundTime;

    //region 发票相关
    /**
     * 申请发票编号
     */
    @Field(value = "InvoiceNo")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @Field(value = "InvoiceStatus")
    private Integer invoiceStatus;

    //endregion


    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        this.invoiceStatus = invoiceStatus;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
    }

    public String getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(String orderAmount) {
        this.orderAmount = orderAmount;
    }

    public LocalDateTime getStartDate() {
        return startDate;
    }

    public void setStartDate(LocalDateTime startDate) {
        this.startDate = startDate;
    }

    public LocalDateTime getEndDate() {
        return endDate;
    }

    public void setEndDate(LocalDateTime endDate) {
        this.endDate = endDate;
    }

    public LocalDateTime getCreatePaymentTime() {
        return createPaymentTime;
    }

    public void setCreatePaymentTime(LocalDateTime createPaymentTime) {
        this.createPaymentTime = createPaymentTime;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getRuleID() {
        return ruleID;
    }

    public void setRuleID(String ruleID) {
        this.ruleID = ruleID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public long getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(long cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getOrderType() {
        return orderType;
    }

    public void setOrderType(Integer orderType) {
        this.orderType = orderType;
    }
}

