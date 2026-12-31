package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 金光华 - 储值卡 - 退款订单
 */
@Document(collection = "JGHStoredRefundOrder")
public class JGHStoredRefundOrder extends BaseIDEntity {

    /**
     * 购买 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 业务 退款编号
     */
    @Field(value = "RefundOrderNo")
    private String refundOrderNo;

    /**
     * 支付中心 退款ID
     */
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /**
     * 储值卡 卡号
     */
    @Field(value = "StoreCardNo")
    private String storeCardNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 购买卡面额
     */
    @Field(value = "DisplayAmount")
    private BigDecimal displayAmount;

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
     * 退款状态
     * 2 退款中
     * 1 退款成功
     * 3 退款失败
     * 4 退卡成功
     */
    @Field(value = "RefundStatus")
    private int refundStatus;



    /**
     * 退款审核信息
     */
    @Field(value = "RefundAuditor")
    private RefundAuditor refundAuditor;

    /**
     * 退款审核状态 1:通过 -1:驳回 0:未审核 -2:直接退款 不审核;
     */
    @Field(value = "RefundAuditStatus")
    private Integer refundAuditStatus = -2;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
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

    public int getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(int refundStatus) {
        this.refundStatus = refundStatus;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public RefundAuditor getRefundAuditor() {
        return refundAuditor;
    }

    public void setRefundAuditor(RefundAuditor refundAuditor) {
        this.refundAuditor = refundAuditor;
    }

    public Integer getRefundAuditStatus() {
        return refundAuditStatus;
    }

    public void setRefundAuditStatus(Integer refundAuditStatus) {
        this.refundAuditStatus = refundAuditStatus;
    }


}
