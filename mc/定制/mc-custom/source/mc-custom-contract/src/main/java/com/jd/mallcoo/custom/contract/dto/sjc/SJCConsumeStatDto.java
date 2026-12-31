package com.jd.mallcoo.custom.contract.dto.sjc;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-12-10
 */
public class SJCConsumeStatDto {
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @ApiModelProperty(value = "用户ID",name = "UserID")
    private long userId;
    /**
     * 注册时间
     */
    @JsonProperty("RegisterTime")
    @ApiModelProperty(value = "注册时间",name = "RegisterTime")
    private LocalDateTime registerTime;
    /**
     * 注册天数
     */
    @JsonProperty("RegisterDay")
    @ApiModelProperty(value = "注册天数",name = "RegisterDay")
    private Long registerDay;
    /**
     * 注册年数
     */
    @JsonProperty("RegisterYear")
    @ApiModelProperty(value = "注册年数",name = "RegisterYear")
    private  Long registerYear;

    /**
     * 当年累计消费次数
     */
    @JsonProperty("ConsumeCount")
    @ApiModelProperty(value = "当年累计消费次数",name = "ConsumeCount")
    private long consumeCount;

    /**
     * 当年累计消费金额
     */
    @JsonProperty("Amount")
    @ApiModelProperty(value = "当年累计消费金额",name = "Amount")
    private Double amount;
    /**
     * 消费同比
     */
    @JsonProperty("AmountCompare")
    @ApiModelProperty(value = "消费同比",name = "AmountCompare")
    private Double amountCompare;
    /**
     * 消费总商户数
     */
    @JsonProperty("ShopCount")
    @ApiModelProperty(value = "消费总商户数",name = "ShopCount")
    private long shopCount;

    /**
     * 会员消费次数的 TOP 3 店铺
     */
    @JsonProperty("Top3Consume")
    @ApiModelProperty(value = "会员消费次数的 TOP 3 店铺",name = "Top3Consume")
    private List<String> top3Consume;
    /**
     * 停车次数
     */
    @JsonProperty("ParkCount")
    @ApiModelProperty(value = "停车次数",name = "ParkCount")
    private int parkCount;
    /**
     * 偏好车场
     */
    @JsonProperty("TopPark")
    @ApiModelProperty(value = "偏好车场",name = "TopPark")
    private String topPark;
    /**
     * 停车缴费使用的会员权益次数
     */
    @JsonProperty("RightsCount")
    @ApiModelProperty(value = "停车缴费使用的会员权益次数",name = "RightsCount")
    private  int rightsCount;
    /**
     * 使用停车券张数
     */
    @JsonProperty("CouponCount")
    @ApiModelProperty(value = "使用停车券张数",name = "CouponCount")
    private int couponCount;
    /**
     * 节约停车费
     */
    @JsonProperty("DiscountAmount")
    @ApiModelProperty(value = "节约停车费",name = "DiscountAmount")
    private Double discountAmount;
    /**
     *海报
     */
    @JsonProperty("TagIndex")
    @ApiModelProperty(value = "0，1，2，3，4，5，6",name = "TagIndex")
    private long tagIndex;

    public Long getRegisterData() {
        if(this.registerDay==null){
            return ChronoUnit.DAYS.between(this.registerTime.toLocalDate(), LocalDateTime.now().toLocalDate())+1L;
        }
        return this.registerDay;
    }

    public void setRegisterDay(Long registerDay) {
        this.registerDay = registerDay;
    }

    public Long getRegisterYear() {
        if(this.registerYear==null){
            return ChronoUnit.YEARS.between(this.registerTime.toLocalDate(), LocalDateTime.now().toLocalDate())+1L;
        }
        return this.registerYear;
    }

    public void setRegisterYear(Long registerYear) {
        this.registerYear = registerYear;
    }


    public void setRegisterDay(long registerDay) {
        this.registerDay = registerDay;
    }

    public long getTagIndex() {
        return this.userId%6;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getRegisterTime() {
        return registerTime;
    }

    public void setRegisterTime(LocalDateTime registerTime) {
        this.registerTime = registerTime;
    }

    public long getConsumeCount() {
        return consumeCount;
    }

    public void setConsumeCount(long consumeCount) {
        this.consumeCount = consumeCount;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getAmountCompare() {
        return amountCompare;
    }

    public void setAmountCompare(Double amountCompare) {
        this.amountCompare = amountCompare;
    }

    public long getShopCount() {
        return shopCount;
    }

    public void setShopCount(long shopCount) {
        this.shopCount = shopCount;
    }

    public List<String> getTop3Consume() {
        return top3Consume;
    }

    public void setTop3Consume(List<String> top3Consume) {
        this.top3Consume = top3Consume;
    }

    public int getParkCount() {
        return parkCount;
    }

    public void setParkCount(int parkCount) {
        this.parkCount = parkCount;
    }

    public String getTopPark() {
        return topPark;
    }

    public void setTopPark(String topPark) {
        this.topPark = topPark;
    }

    public int getRightsCount() {
        return rightsCount;
    }

    public void setRightsCount(int rightsCount) {
        this.rightsCount = rightsCount;
    }

    public int getCouponCount() {
        return couponCount;
    }

    public void setCouponCount(int couponCount) {
        this.couponCount = couponCount;
    }

    public Double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.discountAmount = discountAmount;
    }
}
