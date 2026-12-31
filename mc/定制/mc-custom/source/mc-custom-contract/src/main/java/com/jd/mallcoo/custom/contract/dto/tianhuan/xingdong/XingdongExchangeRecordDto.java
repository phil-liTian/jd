package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026-01-15
 * 型动计划兑换记录信息
 */
public class XingdongExchangeRecordDto {

    /**
     * 记录编号
     */
    @JsonProperty("RecordNo")
    @ApiModelProperty(value = "记录编号", name = "RecordNo")
    private String recordNo;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    @ApiModelProperty(value = "活动ID", name = "ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    @ApiModelProperty(value = "活动名称", name = "ActivityName")
    private String activityName;

    /**
     * 活动第三方ID
     */
    @JsonProperty("ActivityThirdId")
    @ApiModelProperty(value = "活动第三方ID", name = "ActivityThirdId")
    private String activityThirdId;

    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    @ApiModelProperty(value = "分类ID", name = "CategoryId")
    private long categoryId;

    /**
     * 分类名称
     */
    @JsonProperty("CategoryName")
    @ApiModelProperty(value = "分类名称", name = "CategoryName")
    private String categoryName;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    @ApiModelProperty(value = "用户ID", name = "UserId")
    private long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号", name = "Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @ApiModelProperty(value = "会员卡号", name = "CardNo")
    private String cardNo;

    /**
     * 状态
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @JsonProperty("Status")
    @ApiModelProperty(value = "状态 0：未处理 1：失败 2：成功", name = "Status")
    private int status;

    /**
     * 扣积分状态
     */
    @JsonProperty("BonusStatus")
    @ApiModelProperty(value = "扣积分状态", name = "BonusStatus")
    private int bonusStatus;

    /**
     * 发券状态
     */
    @JsonProperty("SendCouponStatus")
    @ApiModelProperty(value = "发券状态", name = "SendCouponStatus")
    private int sendCouponStatus;

    /**
     * 支付方式
     */
    @JsonProperty("PaymentMethod")
    @ApiModelProperty(value = "支付方式", name = "PaymentMethod")
    private int paymentMethod;

    /**
     * 说明
     */
    @JsonProperty("Remarks")
    @ApiModelProperty(value = "说明", name = "Remarks")
    private String remarks;

    /**
     * 猫酷积分
     */
    @JsonProperty("Bonus")
    @ApiModelProperty(value = "猫酷积分", name = "Bonus")
    private long bonus;

    /**
     * 数量
     */
    @JsonProperty("Count")
    @ApiModelProperty(value = "数量", name = "Count")
    private long count;

    /**
     * 券码
     */
    @JsonProperty("CouponNo")
    @ApiModelProperty(value = "券码", name = "CouponNo")
    private String couponNo;

    /**
     * 优惠金额
     */
    @JsonProperty("DiscountAmount")
    @ApiModelProperty(value = "优惠金额", name = "DiscountAmount")
    private BigDecimal discountAmount;

    /**
     * 流水号
     */
    @JsonProperty("SerialNo")
    @ApiModelProperty(value = "流水号", name = "SerialNo")
    private String serialNo;

    /**
     * 消费时间
     */
    @JsonProperty("UseTime")
    @ApiModelProperty(value = "消费时间", name = "UseTime")
    private LocalDateTime useTime;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @ApiModelProperty(value = "创建时间", name = "CreateTime")
    private LocalDateTime createTime;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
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

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(int bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public int getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(int sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public int getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(int paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getSerialNo() {
        return serialNo;
    }

    public void setSerialNo(String serialNo) {
        this.serialNo = serialNo;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}