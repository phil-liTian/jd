package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.common.enums.WuYueEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 吾悦月租车支付订单信息
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车支付订单信息
 */
@Document(collection = "WYPayOrderInfo")
public class WYPayOrderInfo extends BaseMallIdEntity {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 支付订单下单时间
     */
    @Field(value = "PayOrderTime")
    private LocalDateTime payOrderTime;

    /**
     * 缴费单号
     */
    @Field(value = "PayOrderNum")
    private String payOrderNum;

    /**
     * 支付平台交易号
     */
    @Field(value = "TransactionId")
    private String transactionId;

    /**
     * 支付总金额
     */
    @Field(value = "PayTotalAmount")
    private BigDecimal payTotalAmount;

    /**
     * 支付状态
     */
    @Field(value = "PayStatus")
    private Integer payStatus;

    /**
     * 支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 申请单编号
     */
    @Field(value = "FormId")
    private String formId;

    /**
     * 车牌号
     */
    @Field(value = "CarNum")
    private String carNum;

    /**
     * 包月时长
     */
    @Field(value = "MonthlyTime")
    private Integer monthlyTime;

    /**
     * 包月单价
     */
    @Field(value = "MonthlyPrice")
    private BigDecimal monthlyPrice;

    /**
     * 推送状态
     */
    @Field(value = "PushStatus")
    private Integer pushStatus;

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
    @Field(value = "InvaiceStatus")
    private Integer invaiceStatus;
    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    @Field(value = "IsExpire")
    private  Boolean isExpire;

    /**
     * 申请单id
     */
    @Field(value = "ApplyId")
    private Long applyId;


    public Long getApplyId() {
        return applyId;
    }

    public void setApplyId(Long applyId) {
        this.applyId = applyId;
    }

    public Boolean getExpire() {
        return isExpire;
    }

    public void setExpire(Boolean expire) {
        isExpire = expire;
    }

    public String getOrderNo() {
        return orderNo;
    }


    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvaiceStatus() {
        return invaiceStatus;
    }

    public void setInvaiceStatus(Integer invaiceStatus) {
        this.invaiceStatus = invaiceStatus;
    }

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public LocalDateTime getPayOrderTime() {
        return payOrderTime;
    }

    public void setPayOrderTime(LocalDateTime payOrderTime) {
        this.payOrderTime = payOrderTime;
    }

    public String getPayOrderNum() {
        return payOrderNum;
    }

    public void setPayOrderNum(String payOrderNum) {
        this.payOrderNum = payOrderNum;
    }

    public BigDecimal getPayTotalAmount() {
        return payTotalAmount;
    }

    public void setPayTotalAmount(BigDecimal payTotalAmount) {
        this.payTotalAmount = payTotalAmount;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public BigDecimal getMonthlyPrice() {
        return monthlyPrice;
    }

    public void setMonthlyPrice(BigDecimal monthlyPrice) {
        this.monthlyPrice = monthlyPrice;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }
}
