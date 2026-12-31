package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */
@Document(collection = "THNationalImportRecord")
public class NationalImportRecord extends BaseMallIdEntity {

    /**
     * 活动Id
     */
    @Field("ActivityId")
    private  long activityId;
    //region 冗余券的信息
    /**
     * 活动名称
     */
    @Field("ActivityName")
    private  String activityName;

    /**
     * 活动名称
     */
    @Field("ActivityThirdId")
    private  String activityThirdId;

    /**
     * 券码
     */
    @Field("CouponNo")
    private String couponNo;

    /**
     * 券码
     */
    @Field("CouponId")
    private String couponId;

    /**
     * 交易类型
     */
    @Field("TransactionType")
    private  String transactionType;

    /**
     * 总金额
     */
    @Field("AllAmount")
    private  String allAmount;
    /**
     * 优惠金额
     */
    @Field("DiscountAmount")
    private String discountAmount;
    /**
     * 优惠金额
     */
    @Field("PayAmount")
    private String payAmount;
    /**
     * 流水号
     */
    @Field("SerialNo")
    private String serialNo;
    /**
     * 时间
     */
    @Field("Time")
    private String time;
    /**
     * 消耗商户号
     */
    @Field("ConsumeMerchantNo")
    private String consumeMerchantNo;

    public String getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(String payAmount) {
        this.payAmount = payAmount;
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

    public String getConsumeMerchantNo() {
        return consumeMerchantNo;
    }

    public void setConsumeMerchantNo(String consumeMerchantNo) {
        this.consumeMerchantNo = consumeMerchantNo;
    }
}
