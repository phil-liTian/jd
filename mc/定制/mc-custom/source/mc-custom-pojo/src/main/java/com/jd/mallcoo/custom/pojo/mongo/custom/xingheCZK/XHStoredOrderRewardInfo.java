package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.*;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河 提货卡订单 奖励明细扩展表
 */
@Document(collection = "XHStoredOrderRewardInfo")
public class XHStoredOrderRewardInfo extends BaseStringEntity {

    @Field(value = "OrderTime")
    private LocalDateTime orderTime;

    public LocalDateTime getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        this.orderTime = orderTime;
    }

    @Field(value = "UpdateTime")
    private LocalDateTime updateTime;

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    @Field("MallID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 提货卡活动 ID
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;

    /**
     * 活动名称
     */
    @Field(value = "CardActivityTitle")
    private String cardActivityTitle;

    /**
     * 提货卡名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 猫酷会员卡号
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
     * 实付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     * 购卡 优惠金额
     * 膨胀金 = 赠金 （ 折扣优惠 ）
     */
    @Field(value = "PurchasePromotion")
    private BigDecimal purchasePromotion;

    /**
     * 优惠金额 == (券+积分)权益抵扣金额
     */
    @Field(value = "DeductionAmount")
    private BigDecimal deductionAmount;


    /**
     * 张数
     */
    @Field(value = "Num")
    private Integer num;

    /**
     * 订单金额
     */
    @Field(value = "OrderAmount")
    private BigDecimal orderAmount;


    /**
     * 积分值
     */
    @Field(value = "Bonus")
    private Long bonus;


    @Field(value = "CouponList")
    private List<RewardCoupon> couponList;

    /**
     * 券价值
     */
    @Field(value = "CouponAmount")
    private Double couponAmount;


    @Field(value = "StoredCardList")
    private List<RewardStoredCard> storedCardList;

    /**
     * 赠卡价值
     */
    @Field(value = "StoredCardAmount")
    private Double storedCardAmount;

    /**
     * 赠送总价值
     */
    @Field(value = "RewardTotalAmount")
    private Double rewardTotalAmount;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardActivityTitle() {
        return cardActivityTitle;
    }

    public void setCardActivityTitle(String cardActivityTitle) {
        this.cardActivityTitle = cardActivityTitle;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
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

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public BigDecimal getPurchasePromotion() {
        return purchasePromotion;
    }

    public void setPurchasePromotion(BigDecimal purchasePromotion) {
        this.purchasePromotion = purchasePromotion;
    }

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public BigDecimal getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(BigDecimal orderAmount) {
        this.orderAmount = orderAmount;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }

    public List<RewardCoupon> getCouponList() {
        return couponList;
    }

    public void setCouponList(List<RewardCoupon> couponList) {
        this.couponList = couponList;
    }

    public Double getCouponAmount() {
        return couponAmount;
    }

    public void setCouponAmount(Double couponAmount) {
        this.couponAmount = couponAmount;
    }

    public List<RewardStoredCard> getStoredCardList() {
        return storedCardList;
    }

    public void setStoredCardList(List<RewardStoredCard> storedCardList) {
        this.storedCardList = storedCardList;
    }

    public Double getStoredCardAmount() {
        return storedCardAmount;
    }

    public void setStoredCardAmount(Double storedCardAmount) {
        this.storedCardAmount = storedCardAmount;
    }

    public Double getRewardTotalAmount() {
        return rewardTotalAmount;
    }

    public void setRewardTotalAmount(Double rewardTotalAmount) {
        this.rewardTotalAmount = rewardTotalAmount;
    }

    public static class RewardCoupon{
        /**
         * 规则ID
         */
        @Field(value = "RuleID")
        private long ruleID;

        /**
         * 券名称
         */
        @Field(value = "CouponName")
        private String couponName;

        /**
         * 券面值 代金券-抵扣金额
         * 减免金额【代金券专用】
         */
        @Field(value = "ReduceMoney")
        private Double reduceMoney;

        /**
         * 单张成本[元]
         */
        @Field(value = "SingleCosts")
        private double singleCosts;

        public long getRuleID() {
            return ruleID;
        }

        public void setRuleID(long ruleID) {
            this.ruleID = ruleID;
        }

        public String getCouponName() {
            return couponName;
        }

        public void setCouponName(String couponName) {
            this.couponName = couponName;
        }

        public Double getReduceMoney() {
            return reduceMoney;
        }

        public void setReduceMoney(Double reduceMoney) {
            this.reduceMoney = reduceMoney;
        }

        public double getSingleCosts() {
            return singleCosts;
        }

        public void setSingleCosts(double singleCosts) {
            this.singleCosts = singleCosts;
        }
    }
    public static class RewardStoredCard{
        /**
         * 赠卡 提货卡 ID
         */
        @Field(value = "CardActID")
        private long cardActID;

        /**
         * 提货卡类型
         * 1: COCO提货卡
         * 2: 品类提货卡
         */
        @Field(value = "CardType")
        private Integer cardType;

        /**
         * 赠卡 提货卡 制卡成功 卡号
         */
        @Field(value = "StoreCardNo")
        private String storeCardNo;

        /**
         * 赠卡面额
         */
        @Field(value = "DisplayAmount")
        private BigDecimal displayAmount;

        public long getCardActID() {
            return cardActID;
        }

        public void setCardActID(long cardActID) {
            this.cardActID = cardActID;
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

        public BigDecimal getDisplayAmount() {
            return displayAmount;
        }

        public void setDisplayAmount(BigDecimal displayAmount) {
            this.displayAmount = displayAmount;
        }
    }
}
