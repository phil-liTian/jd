package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */
public class ImportRecordDto {

    /**
     * 活动Id
     */
    @JsonProperty("ActivityId")
    @ExcelIgnore
    private  long activityId;
    //region 冗余券的信息
    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    @ExcelIgnore
    private  String activityName;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityThirdId")
    @ExcelIgnore
    private  String activityThirdId;

    /**
     * 券码
     */
    @ExcelProperty(index = 1, value = "优惠Id")
    @JsonProperty("CouponNo")
    private String couponNo;

    /**
     * 券码
     */
    @JsonProperty("CouponId")
    @ExcelProperty(index = 0, value = "批次ID")
    private String couponId;

    /**
     * 交易类型
     */
    @JsonProperty("TransactionType")
    @ExcelProperty(index = 4, value = "交易类型")
    private  String transactionType;

    /**
     * 总金额
     */
    @JsonProperty("AllAmount")
    @ExcelProperty(index = 3, value = "订单总金额")
    private  String allAmount;

    /**
     * 优惠金额
     */
    @JsonProperty("DiscountAmount")
    @ExcelProperty(index = 2, value = "优惠金额")
    private String discountAmount;

    /**
     * 优惠金额
     */
    @JsonProperty("PayAmount")
    @ExcelIgnore
    private String payAmount;

    public String getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(String payAmount) {
        this.payAmount = payAmount;
    }

    /**
     * 流水号
     */
    @JsonProperty("SerialNo")
    @ExcelProperty(index = 5, value = "支付单号")
    private String serialNo;
    /**
     * 时间
     */
    @JsonProperty("Time")
    @ExcelProperty(index = 6, value = "消耗时间")
    private String time;
    /**
     *
     */
    @JsonProperty("Remarks")
    @ExcelProperty(index = 7, value = "备注")
    private  String  remarks;
    /**
     * 消耗商户号
     */
    @JsonProperty("ConsumeMerchantNo")
    @ExcelProperty(index = 8, value = "消耗商户号")
    private String consumeMerchantNo;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getConsumeMerchantNo() {
        return consumeMerchantNo;
    }

    public void setConsumeMerchantNo(String consumeMerchantNo) {
        this.consumeMerchantNo = consumeMerchantNo;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getActivityThirdId() {
        return activityThirdId;
    }

    public void setActivityThirdId(String activityThirdId) {
        this.activityThirdId = activityThirdId;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public String getCouponId() {
        return couponId;
    }

    public void setCouponId(String couponId) {
        this.couponId = couponId;
    }

    public String getTransactionType() {
        return transactionType;
    }

    public void setTransactionType(String transactionType) {
        this.transactionType = transactionType;
    }

    public String getAllAmount() {
        return allAmount;
    }

    public void setAllAmount(String allAmount) {
        this.allAmount = allAmount;
    }

    public String getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(String discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getSerialNo() {
        return serialNo;
    }

    public void setSerialNo(String serialNo) {
        this.serialNo = serialNo;
    }

    public String getTime() {
        return time;
    }

    public void setTime(String time) {
        this.time = time;
    }
}
