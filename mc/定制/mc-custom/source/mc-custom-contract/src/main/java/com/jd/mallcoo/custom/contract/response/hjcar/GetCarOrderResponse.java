package com.jd.mallcoo.custom.contract.response.hjcar;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.OrderStatusEnum;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.CarOrderStatusEnum;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 荟聚 月租车订单
 */
public class GetCarOrderResponse {

    @ApiModelProperty(value = "ID")
    private long id;

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    /**
     * 套餐名称
     */
    @ApiModelProperty(value = "套餐名称")
    private String title;

    @ApiModelProperty(value = "套餐ID")
    private String ruleID;

    /**
     * UID
     */
//    @ApiModelProperty(value = "用户ID")
//    private Long userID;

    /**
     * 手机号
     */
//    @ApiModelProperty(value = "手机号")
//    private String mobile;

    /**
     * 会员卡号
     */
//    @ApiModelProperty(value = "会员卡号")
//    private String cardNo;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "PlateNo")
    private String plateNo;

    /**
     * 单次购买时长（天）
     */
    @ApiModelProperty(value = "购买时长（天）")
    private Integer day;


    /**
     * 套餐金额
     */
    @ApiModelProperty(value = "套餐金额")
    private String orderAmount;


    /**
     * 生效日期
     */
    @ApiModelProperty(value = "生效日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;
    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;

    /**
     * 创建支付单时间
     */
    @ApiModelProperty(value = "创建支付单时间")
    private LocalDateTime createPaymentTime;

    /**
     *  支付金额
     */
    @ApiModelProperty(value = "支付金额")
    private BigDecimal payAmount;

    /**
     *  支付方式 支付渠道 PayTypeEnum
     */
    @ApiModelProperty(value = "支付方式")
    private Integer payChannel;

    /**
     *  支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payTime;

    /**
     * 支付状态 PayStatus
     */
    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;
    private String payStatusStr;


    /**
     * 订单状态 LeaseOrderStatus
     */
    @ApiModelProperty(value = "订单状态")
    private Integer orderStatus;
    private String orderStatusStr;

    @ApiModelProperty(value = "系统时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime systemDate;

    @ApiModelProperty(value = "支付单ID")
    private String payOrderID;

    @ApiModelProperty(value = "创建日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "更新日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 申请发票编号
     */
    @ApiModelProperty(value = "申请发票编号")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @ApiModelProperty(value = "开票状态")
    private Integer invoiceStatus;

    @ApiModelProperty(value = "当前车牌已有待生效订单")
    private boolean hasRenewal;

    @ApiModelProperty(value = "订单类型：1：正常订单；2续费订单")
    private Integer orderType;

    public Integer getOrderType() {
        return orderType;
    }

    public void setOrderType(Integer orderType) {
        this.orderType = orderType;
    }

    public boolean isHasRenewal() {
        return hasRenewal;
    }

    public void setHasRenewal(boolean hasRenewal) {
        this.hasRenewal = hasRenewal;
    }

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

    public String getRuleID() {
        return ruleID;
    }

    public void setRuleID(String ruleID) {
        this.ruleID = ruleID;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public LocalDateTime getSystemDate() {
        if(systemDate == null){
            systemDate = LocalDateTime.now();
        }
        return systemDate;
    }

    public void setSystemDate(LocalDateTime systemDate) {
        this.systemDate = systemDate;
    }

    public String getPayStatusStr() {
        return payStatusStr;
    }

    public void setPayStatusStr(String payStatusStr) {
        this.payStatusStr = payStatusStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

//    public Long getUserID() {
//        return userID;
//    }
//
//    public void setUserID(Long userID) {
//        this.userID = userID;
//    }
//
//    public String getMobile() {
//        return mobile;
//    }
//
//    public void setMobile(String mobile) {
//        this.mobile = mobile;
//    }
//
//    public String getCardNo() {
//        return cardNo;
//    }
//
//    public void setCardNo(String cardNo) {
//        this.cardNo = cardNo;
//    }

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
        if(payStatus != null){
            this.payStatusStr = PayStatusEnum.getDesc(payStatus);
        }
        this.payStatus = payStatus;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        if(orderStatus != null){
            this.orderStatusStr = CarOrderStatusEnum.getDesc(orderStatus);
        }
        this.orderStatus = orderStatus;
    }
}
