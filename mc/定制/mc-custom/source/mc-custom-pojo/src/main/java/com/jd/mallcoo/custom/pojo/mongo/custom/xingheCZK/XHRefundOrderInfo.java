package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河支付单-退款信息表
 */
@Document(collection = "XHRefundOrderInfo")
public class XHRefundOrderInfo extends BaseIDEntity {

    /**
     * 业务 退款编号
     */
    @Field(value = "RefundOrderNo")
    private String refundOrderNo;

    /**
     * 支付单 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 支付中心 - 交易单号 支付单ID
     */
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 支付中心 退款ID
     */
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /**
     * 卡类型
     * 0：主卡
     * 1：通用卡
     * 2：品类卡
     */
    @Field(value = "CardType")
    private Integer cardType;

    /**
     * 退款类型
     * 1：支付成功 用户退款
     * 2：支付失败，主动退款
     */
    @Field(value = "RefundType")
    private Integer refundType;

    @Field(value = "RetryCount")
    private int retryCount;


    /**
     * 退款 提货卡 卡号
     */
    @Field(value = "StoreCardNo")
    private String storeCardNo;

    /**
     * 付款商户ID
     */
    @Field(value = "ShopID")
    private long shopID;
    /**
     * 付款商户名称
     */
    @Field(value = "ShopName")
    private String shopName;

    /**
     * 付款商户Code
     */
    @Field(value = "ShopCode")
    private String shopCode;

    /**
     * 退款状态
     * 2 退款中
     * 1 退款成功
     * 3 退款失败
     */
    @Field(value = "RefundStatus")
    private int refundStatus;

    /**
     * 退款金额
     */
    @Field(value = "RefundAmount")
    private BigDecimal refundAmount;

    /**
     * 退款单 创建时间
     */
    @Field(value = "RefundTime")
    private LocalDateTime refundTime;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;


    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;


    public int getRetryCount() {
        return retryCount;
    }

    public void setRetryCount(int retryCount) {
        this.retryCount = retryCount;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public Integer getRefundType() {
        return refundType;
    }

    public void setRefundType(Integer refundType) {
        this.refundType = refundType;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public int getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(int refundStatus) {
        this.refundStatus = refundStatus;
    }

    public BigDecimal getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(BigDecimal refundAmount) {
        this.refundAmount = refundAmount;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }
}
