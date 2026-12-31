package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.UploadDataBase;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */
public class ImportRecordRequest extends UploadDataBase {
    @JsonProperty("MallID")
    @ExcelIgnore
    private long mallId;
    /**
     * 券码
     */
    @JsonProperty("CouponNo")
    @ExcelProperty(index = 1)
    private String couponNo;

    /**
     * 券码
     */
    @JsonProperty("DiscountType")
    @ExcelProperty(index = 2)
    private String discountType;
    /**
     * 券码
     */
    @JsonProperty("CouponId")
    @ExcelProperty(index = 0)
    private String couponId;

    /**
     * 交易类型
     */
    @JsonProperty("TransactionType")
    @ExcelProperty(index = 5)
    private  String transactionType;

    /**
     * 总金额
     */
    @JsonProperty("AllAmount")
    @ExcelProperty(index = 4)
    private  String allAmount;
    /**
     * 优惠金额
     */
    @ExcelProperty(index = 3)
    @JsonProperty("DiscountAmount")
    private String discountAmount;

    /**
     * 流水号
     */
    @JsonProperty("SerialNo")
    @ExcelProperty(index = 6)
    private String serialNo;
    /**
     * 时间
     */
    @JsonProperty("Time")
    @ExcelProperty(index = 7)
    private String time;

    /**
     * 消耗商户号
     */
    @JsonProperty("ConsumeMerchantNo")
    @ExcelProperty(index = 8)
    private String consumeMerchantNo;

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

    public String getDiscountType() {
        return discountType;
    }

    public void setDiscountType(String discountType) {
        this.discountType = discountType;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public String getConsumeMerchantNo() {
        return consumeMerchantNo;
    }

    public void setConsumeMerchantNo(String consumeMerchantNo) {
        this.consumeMerchantNo = consumeMerchantNo;
    }
}
