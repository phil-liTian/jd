package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "THGreenActiveReward")
@AutoRepository
public class THGreenActiveReward extends BusinessLongEntity {
    /**
     * 活动id
     */
    @Field("ActiveId")
    private Long activeId;
    /**
     * 活动名称
     */
    @Field("ActiveName")
    private String activeName;

    /**
     * 任务类型
     * 1：绿色消费
     * 2：绿动有礼
     * 3：低碳出行
     */
    @Field("TaskType")
    private Integer taskType;
    /**
     * 1:积分
     * 2：券
     */
    @Field("RewardType")
    private Integer rewardType;

    /**
     * 奖励积分值
     */
    @Field("Bonus")
    private Double bonus;
    /**
     * 积分奖励唯一标识
     */
    @Field("BonusRefId")
    private String bonusRefId;


    /**
     * 奖励券码
     */
    @Field("CouponCode")
    private String couponCode;
    /**
     * 奖励券名称
     */
    @Field("CouponName")
    private String couponName;
    /**
     * 页面气泡是否点击
     * 积分奖励点击后发放，券奖励立即发放(券奖励时此字段只标识是否点击过)
     */
    @Field("Clicked")
    private Boolean clicked;

    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("CardNo")
    private String cardNo;

    @Field("TradeID")
    private String tradeID;

    @Field("StepId")
    private Long stepId;

    @Field("RewardOrderId")
    private Long rewardOrderId;
    @Field("TimesReward")
    private Boolean timesReward;
    @Field("TradeTime")
    private LocalDateTime tradeTime;
    @Field("Amount")
    private Double amount;
    @Field("ShopCode")
    private String shopCode;
    @Field("ShopName")
    private String shopName;
    @Field("ShopID")
    private Long shopID;
    @Field("GrantTime")
    private LocalDateTime grantTime;
    /**
     * 发放状态
     * 0：待发放
     * 1：已发放
     * -1：发放失败
     */
    @Field("Status")
    private Integer status;
    @Field("Msg")
    private String msg;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getGrantTime() {
        return grantTime;
    }

    public void setGrantTime(LocalDateTime grantTime) {
        this.grantTime = grantTime;
    }



    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Boolean getTimesReward() {
        return timesReward;
    }

    public void setTimesReward(Boolean timesReward) {
        this.timesReward = timesReward;
    }

    public Long getRewardOrderId() {
        return rewardOrderId;
    }

    public void setRewardOrderId(Long rewardOrderId) {
        this.rewardOrderId = rewardOrderId;
    }

    public Long getStepId() {
        return stepId;
    }

    public void setStepId(Long stepId) {
        this.stepId = stepId;
    }

    public String getBonusRefId() {
        return bonusRefId;
    }

    public void setBonusRefId(String bonusRefId) {
        this.bonusRefId = bonusRefId;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    public String getActiveName() {
        return activeName;
    }

    public void setActiveName(String activeName) {
        this.activeName = activeName;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Boolean getClicked() {
        return clicked;
    }

    public void setClicked(Boolean clicked) {
        this.clicked = clicked;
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
}
