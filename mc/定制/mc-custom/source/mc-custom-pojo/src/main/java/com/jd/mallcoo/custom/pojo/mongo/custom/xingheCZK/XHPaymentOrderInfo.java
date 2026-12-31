package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河支付单- 支付、付款信息表
 */
@Document(collection = "XHPaymentOrderInfo")
public class XHPaymentOrderInfo extends BaseIDEntity {

    /**
     * 订单编号 - 流水号
     */
    @Field(value = "OrderNo")
    private String orderNo;
//
//    /**
//     * 银商 - 支付流水号(扣款回调)
//     */
//    @Field(value = "TxnID")
//    private String txnID;

    /**
     * 支付中心 - 交易单号 支付单ID（）
     */
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 实付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     * 可退余额
     */
    @Field(value = "RefundableAmount")
    private Long refundableAmountLong;

    /**
     * 是否可退款
     */
    @Field(value = "HasRefundable")
    private Boolean hasRefundable;

    /**
     * 支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 付款卡类型
     * 0：主卡
     * 1：通用卡
     * 2：品类卡
     */
    @Field(value = "CardType")
    private Integer cardType;
    /**
     * 付款提货卡号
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
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "已取消"
     * 2, "支付失败"
     * 3, "支付成功"
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    @Field(value = "Mobile")
    private String mobile;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

//    public String getTxnID() {
//        return txnID;
//    }
//
//    public void setTxnID(String txnID) {
//        this.txnID = txnID;
//    }


    public Boolean getHasRefundable() {
        return hasRefundable;
    }

    public void setHasRefundable(Boolean hasRefundable) {
        this.hasRefundable = hasRefundable;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }


    public Long getRefundableAmountLong() {
        return refundableAmountLong;
    }

    public void setRefundableAmountLong(Long refundableAmountLong) {
        if(refundableAmountLong != null && refundableAmountLong > 0){
            this.hasRefundable = true;
        }else {
            this.hasRefundable = false;
        }
        this.refundableAmountLong = refundableAmountLong;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }
}
