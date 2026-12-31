package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;

/**
 * 租借订单
 * @author mallcoo
 */
@Document(collection = "LeaseOrder")
public class LeaseOrder extends BaseEntity {

    public LeaseOrder() {
        this.logs = new ArrayList<>();
        this.dateLimitType = 1; // 默认固定时段
    }

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 物品ID
     */
    @Field("LID")
    private long lid;

    /**
     * 物品名称
     */
    @Field("LName")
    private String lName;

    /**
     * 订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 用户ID
     */
    @Field("UID")
    private long uid;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 租借数量
     */
    @Field("Num")
    private int num;

    /**
     * 押金金额
     */
    @Field("Amount")
    private double amount;

    /**
     * 预约时间
     */
    @Field("ReservationTime")
    private LocalDateTime reservationTime;

    /**
     * 支付时间
     */
    @Field("PayTime")
    private LocalDateTime payTime;

    /**
     * 租借时间
     */
    @Field("LeaseTime")
    private LocalDateTime leaseTime;

    /**
     * 归还时间
     */
    @Field("RemandTime")
    private LocalDateTime remandTime;

    /**
     * 限制归还时间
     */
    @Field("RemandLimitTime")
    private LocalDateTime remandLimitTime;

    /**
     * 支付方式
     */
    @Field("PayType")
    private int payType;

    /**
     * 支付单ID
     */
    @Field("PayOrderID")
    private String payOrderId;

    /**
     * 退款ID
     */
    @Field("refundOrderID")
    private String refundOrderId;

    /**
     * 支付平台交易号
     */
    @Field("PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /**
     * 订单状态
     */
    @Field("Status")
    private int status;

    /**
     * 操作日志
     */
    @Field("Logs")
    private List<LeaseOrderRecordLog> logs;

    /**
     * 租借期限 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
     */
    @Field("LeaseTimeLimit")
    private String leaseTimeLimit;

    /**
     * 期限临近时间-分
     */
    @Field("LeaseTimeLimitNear")
    private int leaseTimeLimitNear;

    /**
     * 物品租借期限
     */
    @Field("DateLimitType")
    private int dateLimitType;

    /**
     * 遗失备注
     */
    @Field("LossRemark")
    private String lossRemark;

    /**
     * 是否开启积分兑换
     */
    @Field("IsOpenBonusExchange")
    private boolean isOpenBonusExchange;

    @Field("ServiceCharge")
    private ServiceCharge serviceCharge;

    /**
     * 使用费+超时费订单号
     */
    @Field("UFOrderNo")
    private String ufOrderNo;

    /**
     * 使用费+超时费金额
     */
    @Field("UFAmount")
    private double ufAmount;

    /**
     * 使用费支付方式
     */
    @Field("UFPayType")
    private int ufPayType;

    /**
     * 使用费支付单ID
     */
    @Field("UFPayOrderID")
    private String ufPayOrderId;

    /**
     * 使用费退款ID
     */
    @Field("UFRefundOrderID")
    private String ufRefundOrderId;

    /**
     * 使用费支付平台交易号
     */
    @Field("UFPaymentPlatformTradeNo")
    private String ufPaymentPlatformTradeNo;

    /**
     * 使用费订单状态
     */
    @Field("UFStatus")
    private int ufStatus;

    /**
     * 使用费支付时间
     */
    @Field("UFPayTime")
    private LocalDateTime ufPayTime;

    /**
     * 领取点
     */
    @Field("ReceivekAddress")
    private StockAddress receivekAddress;

    /**
     * 归还地点
     */
    @Field("RemandAddress")
    private StockAddress remandAddress;

    /**
     * 超时费
     */
    @Field("OverTimeMoney")
    private double overTimeMoney;

    /**
     * 退款成功时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

    /**
     * 使用费支付单创建时间
     */
    @Field("UFCreateTime")
    private LocalDateTime ufCreateTime;

    /**
     * 使用费抵扣积分
     */
    @Field("UFUseBonus")
    private Double ufUseBonus;

    /**
     * 积分兑换现金比例 1元=100积分默认
     */
    @Field("BonusExchange")
    private Integer bonusExchange;

    // Getters and Setters

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getLid() {
        return lid;
    }

    public void setLid(long lid) {
        this.lid = lid;
    }

    public String getLName() {
        return lName;
    }

    public void setLName(String lName) {
        this.lName = lName;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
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

    public int getNum() {
        return num;
    }

    public void setNum(int num) {
        this.num = num;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public LocalDateTime getLeaseTime() {
        return leaseTime;
    }

    public void setLeaseTime(LocalDateTime leaseTime) {
        this.leaseTime = leaseTime;
    }

    public LocalDateTime getRemandTime() {
        return remandTime;
    }

    public void setRemandTime(LocalDateTime remandTime) {
        this.remandTime = remandTime;
    }

    public LocalDateTime getRemandLimitTime() {
        return remandLimitTime;
    }

    public void setRemandLimitTime(LocalDateTime remandLimitTime) {
        this.remandLimitTime = remandLimitTime;
    }

    public int getPayType() {
        return payType;
    }

    public void setPayType(int payType) {
        this.payType = payType;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getRefundOrderId() {
        return refundOrderId;
    }

    public void setRefundOrderId(String refundOrderId) {
        this.refundOrderId = refundOrderId;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<LeaseOrderRecordLog> getLogs() {
        return logs;
    }

    public void setLogs(List<LeaseOrderRecordLog> logs) {
        this.logs = logs;
    }

    public String getLeaseTimeLimit() {
        return leaseTimeLimit;
    }

    public void setLeaseTimeLimit(String leaseTimeLimit) {
        this.leaseTimeLimit = leaseTimeLimit;
    }

    public int getLeaseTimeLimitNear() {
        return leaseTimeLimitNear;
    }

    public void setLeaseTimeLimitNear(int leaseTimeLimitNear) {
        this.leaseTimeLimitNear = leaseTimeLimitNear;
    }

    public int getDateLimitType() {
        return dateLimitType;
    }

    public void setDateLimitType(int dateLimitType) {
        this.dateLimitType = dateLimitType;
    }

    public String getLossRemark() {
        return lossRemark;
    }

    public void setLossRemark(String lossRemark) {
        this.lossRemark = lossRemark;
    }

    public boolean isOpenBonusExchange() {
        return isOpenBonusExchange;
    }

    public void setOpenBonusExchange(boolean openBonusExchange) {
        this.isOpenBonusExchange = openBonusExchange;
    }

    public String getUfOrderNo() {
        return ufOrderNo;
    }

    public void setUfOrderNo(String ufOrderNo) {
        this.ufOrderNo = ufOrderNo;
    }

    public double getUfAmount() {
        return ufAmount;
    }

    public void setUfAmount(double ufAmount) {
        this.ufAmount = ufAmount;
    }

    public int getUfPayType() {
        return ufPayType;
    }

    public void setUfPayType(int ufPayType) {
        this.ufPayType = ufPayType;
    }

    public String getUfPayOrderId() {
        return ufPayOrderId;
    }

    public void setUfPayOrderId(String ufPayOrderId) {
        this.ufPayOrderId = ufPayOrderId;
    }

    public String getUfRefundOrderId() {
        return ufRefundOrderId;
    }

    public void setUfRefundOrderId(String ufRefundOrderId) {
        this.ufRefundOrderId = ufRefundOrderId;
    }

    public String getUfPaymentPlatformTradeNo() {
        return ufPaymentPlatformTradeNo;
    }

    public void setUfPaymentPlatformTradeNo(String ufPaymentPlatformTradeNo) {
        this.ufPaymentPlatformTradeNo = ufPaymentPlatformTradeNo;
    }

    public int getUfStatus() {
        return ufStatus;
    }

    public void setUfStatus(int ufStatus) {
        this.ufStatus = ufStatus;
    }

    public LocalDateTime getUfPayTime() {
        return ufPayTime;
    }

    public void setUfPayTime(LocalDateTime ufPayTime) {
        this.ufPayTime = ufPayTime;
    }

    public StockAddress getReceivekAddress() {
        return receivekAddress;
    }

    public void setReceivekAddress(StockAddress receivekAddress) {
        this.receivekAddress = receivekAddress;
    }

    public StockAddress getRemandAddress() {
        return remandAddress;
    }

    public void setRemandAddress(StockAddress remandAddress) {
        this.remandAddress = remandAddress;
    }

    public double getOverTimeMoney() {
        return overTimeMoney;
    }

    public void setOverTimeMoney(double overTimeMoney) {
        this.overTimeMoney = overTimeMoney;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public LocalDateTime getUfCreateTime() {
        return ufCreateTime;
    }

    public void setUfCreateTime(LocalDateTime ufCreateTime) {
        this.ufCreateTime = ufCreateTime;
    }

    public Double getUfUseBonus() {
        return ufUseBonus;
    }

    public void setUfUseBonus(Double ufUseBonus) {
        this.ufUseBonus = ufUseBonus;
    }

    public Integer getBonusExchange() {
        return bonusExchange;
    }

    public void setBonusExchange(Integer bonusExchange) {
        this.bonusExchange = bonusExchange;
    }

    public ServiceCharge getServiceCharge() {
        return serviceCharge;
    }

    public void setServiceCharge(ServiceCharge serviceCharge) {
        this.serviceCharge = serviceCharge;
    }

    public String getlName() {
        return lName;
    }

    public void setlName(String lName) {
        this.lName = lName;
    }
}
