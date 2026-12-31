package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetStoredOrderRewardListResponse {

    @ApiModelProperty(value = "提货卡订单编号")
    @ExcelProperty("订单编号")
    private String orderNo;

    @ApiModelProperty(value = "提货卡活动 ID")
    @ExcelIgnore
    private long cardActivityID;

    @ApiModelProperty(value = "提货卡活动名称")
    @ExcelProperty("提货卡活动名称")
    private String cardActivityTitle;

    @ApiModelProperty(value = "提货卡名称")
    @ExcelIgnore
    private String cardName;

    @ApiModelProperty(value = "购买卡面额")
    @ExcelProperty("购买卡面额")
    private BigDecimal displayAmount;

    @ApiModelProperty(value = "张数")
    @ExcelProperty("张数")
    private Integer num;

    @ApiModelProperty(value = "订单金额")
    @ExcelProperty("订单金额")
    private BigDecimal orderAmount;
    /**
     * 购卡 优惠金额
     * 膨胀金 = 赠金 （ 折扣优惠 ）
     */
    @ApiModelProperty(value = "优惠金额")
    @ExcelIgnore
    private BigDecimal purchasePromotion;

    /**
     * 优惠金额 == (券+积分)权益抵扣金额
     */
    @ApiModelProperty(value = "抵扣金额")
    @ExcelProperty("抵扣金额")
    private BigDecimal deductionAmount;

    @ApiModelProperty(value = "实付金额")
    @ExcelProperty("实付金额")
    private BigDecimal payAmount;

    /**
     * 赠送总价值
     */
    @ApiModelProperty(value = "奖励总价值")
    @ExcelProperty("奖励总价值")
    private Double rewardTotalAmount;

    @ApiModelProperty(value = "赠卡类型")
    @ExcelProperty("赠卡类型")
    private String rewardCardTypeStr;

    @ApiModelProperty(value = "赠卡卡号")
    @ExcelProperty("赠卡卡号")
    private String rewardCardNoStr;

    @ApiModelProperty(value = "赠卡面值")
    @ExcelProperty("赠卡面值")
    private BigDecimal rewardCardDisplayAmount;

    @ApiModelProperty(value = "赠卡数量")
    @ExcelProperty("赠卡数量")
    private Long rewardCardNum;

    /**
     * 赠卡价值
     */
    @ApiModelProperty(value = "赠卡价值")
    @ExcelProperty("赠卡价值")
    private Double storedCardAmount;

    @ApiModelProperty(value = "赠券名称")
    @ExcelProperty("赠券名称")
    private String rewardCouponName;

    @ApiModelProperty(value = "赠券数量")
    @ExcelProperty("赠券数量")
    private Long rewardCouponNum;

    @ApiModelProperty(value = "赠券面值")
    @ExcelProperty("赠券面值")
    private Double rewardCouponAmount;

    /**
     * 券价值
     * 成本
     */
    @ApiModelProperty(value = "赠券价值")
    @ExcelProperty("赠券价值")
    private Double couponAmount;

    /**
     * 积分值
     */
    @ApiModelProperty(value = "积分值")
    @ExcelProperty("赠积分")
    private Long bonus;

    /**
     * 猫酷会员卡号
     */
    @ApiModelProperty(value = "会员号")
    @ExcelProperty("会员号")
    private String cardNo;

    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;


    @ApiModelProperty(value = "CouponList")
    @ExcelIgnore
    private List<RewardCouponModel> couponList;


    @ApiModelProperty(value = "StoredCardList")
    @ExcelIgnore
    private List<RewardStoredCardModel> storedCardList;


    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime orderTime;
    @ExcelProperty("下单时间")
    private String orderTimeStr;

    public LocalDateTime getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        if(orderTime != null){
            this.orderTimeStr = DateTimeUtil.getLocalDateTimeToStr(orderTime,"");
        }
        this.orderTime = orderTime;
    }

    public String getOrderTimeStr() {
        return orderTimeStr;
    }

    public void setOrderTimeStr(String orderTimeStr) {
        this.orderTimeStr = orderTimeStr;
    }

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

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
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

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public Double getRewardTotalAmount() {
        return rewardTotalAmount;
    }

    public void setRewardTotalAmount(Double rewardTotalAmount) {
        this.rewardTotalAmount = rewardTotalAmount;
    }

    public String getRewardCardTypeStr() {
        return rewardCardTypeStr;
    }

    public void setRewardCardTypeStr(String rewardCardTypeStr) {
        this.rewardCardTypeStr = rewardCardTypeStr;
    }

    public String getRewardCardNoStr() {
        return rewardCardNoStr;
    }

    public void setRewardCardNoStr(String rewardCardNoStr) {
        this.rewardCardNoStr = rewardCardNoStr;
    }

    public BigDecimal getRewardCardDisplayAmount() {
        return rewardCardDisplayAmount;
    }

    public void setRewardCardDisplayAmount(BigDecimal rewardCardDisplayAmount) {
        this.rewardCardDisplayAmount = rewardCardDisplayAmount;
    }

    public Long getRewardCardNum() {
        return rewardCardNum;
    }

    public void setRewardCardNum(Long rewardCardNum) {
        this.rewardCardNum = rewardCardNum;
    }

    public Double getStoredCardAmount() {
        return storedCardAmount;
    }

    public void setStoredCardAmount(Double storedCardAmount) {
        this.storedCardAmount = storedCardAmount;
    }

    public String getRewardCouponName() {
        return rewardCouponName;
    }

    public void setRewardCouponName(String rewardCouponName) {
        this.rewardCouponName = rewardCouponName;
    }

    public Long getRewardCouponNum() {
        return rewardCouponNum;
    }

    public void setRewardCouponNum(Long rewardCouponNum) {
        this.rewardCouponNum = rewardCouponNum;
    }

    public Double getRewardCouponAmount() {
        return rewardCouponAmount;
    }

    public void setRewardCouponAmount(Double rewardCouponAmount) {
        this.rewardCouponAmount = rewardCouponAmount;
    }

    public Double getCouponAmount() {
        return couponAmount;
    }

    public void setCouponAmount(Double couponAmount) {
        this.couponAmount = couponAmount;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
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

    public List<RewardCouponModel> getCouponList() {
        return couponList;
    }

    public void setCouponList(List<RewardCouponModel> couponList) {
        this.couponList = couponList;
    }

    public List<RewardStoredCardModel> getStoredCardList() {
        return storedCardList;
    }

    public void setStoredCardList(List<RewardStoredCardModel> storedCardList) {
        this.storedCardList = storedCardList;
    }

    public static class RewardCouponModel{
        /**
         * 规则ID
         */
        @ApiModelProperty(value = "RuleID")
        private long ruleID;

        /**
         * 券名称
         */
        @ApiModelProperty(value = "CouponName")
        private String couponName;

        /**
         * 券面值 代金券-抵扣金额
         * 减免金额【代金券专用】
         */
        @ApiModelProperty(value = "ReduceMoney")
        private Double reduceMoney;

        /**
         * 单张成本[元]
         */
        @ApiModelProperty(value = "SingleCosts")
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
    public static class RewardStoredCardModel{
        /**
         * 赠卡 提货卡 ID
         */
        @ApiModelProperty(value = "CardActID")
        private long cardActID;

        /**
         * 提货卡类型
         * 1: COCO提货卡
         * 2: 品类提货卡
         */
        @ApiModelProperty(value = "CardType")
        private Integer cardType;
        private String cardTypeStr;

        /**
         * 赠卡 提货卡 制卡成功 卡号
         */
        @ApiModelProperty(value = "StoreCardNo")
        private String storeCardNo;

        /**
         * 赠卡面额
         */
        @ApiModelProperty(value = "DisplayAmount")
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
            String cardTypeStr = "";
            if(cardType != null){
                switch(cardType){
                    case 0:
                    case 3:
                        cardTypeStr = "电子主卡充值";
                        break;
                    case 1:
                        cardTypeStr = "通用提货卡";
                        break;
                    case 2:
                        cardTypeStr = "品类提货卡";
                        break;
                    default:
                        break;
                }
            }
            this.cardTypeStr = cardTypeStr;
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

        public String getCardTypeStr() {
            return cardTypeStr;
        }

        public void setCardTypeStr(String cardTypeStr) {
            this.cardTypeStr = cardTypeStr;
        }
    }

}
