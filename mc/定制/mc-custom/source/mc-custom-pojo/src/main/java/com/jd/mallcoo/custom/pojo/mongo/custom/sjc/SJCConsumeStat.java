package com.jd.mallcoo.custom.pojo.mongo.custom.sjc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-12-10
 */
@Document(value = "SJCConsumeStat")
public class SJCConsumeStat extends BaseIDEntity {
    //
    //MallID LONG
    //UserID LONG               #用户ID
    //RegisterTime DATE         #注册时间
    //RegisterDay INT           #注册天数
    //RegisterYear INT          #注册年数
    //ConsumeCount LONG         #当年累计消费次数
    //Amount DOUBLE             #当年累计消费金额
    //AmountCompare DOUBLE      #消费同比
    //ShopCount LONG            #消费总商户数
    //Top3Consume ARRAY         #消费偏好店铺
    //ParkCount INT             #停车次数
    //TopPark STRING            #偏好车场
    //RightsCount INT           #停车缴费使用的会员权益次数
    //CouponCount INT           #使用停车券张数
    //DiscountAmount DOUBLE     #节约停车费
    //CreateTime DATE
    //UpdateTime DATE
    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;
    /**
     * 注册时间
     */
    @Field("RegisterTime")
    private LocalDateTime registerTime;
    /**
     * 注册天数
     */
    @Field("RegisterDay")
    private long registerDay;
    /**
     * 注册年数
     */
    @Field("RegisterYear")
    private  long registerYear;

    /**
     * 当年累计消费次数
     */
    @Field("ConsumeCount")
    private long consumeCount;

    /**
     * 当年累计消费金额
     */
    @Field("Amount")
    private Double amount;
    /**
     * 消费同比
     */
    @Field("AmountCompare")
    private Double amountCompare;
    /**
     * 消费总商户数
     */
    @Field("ShopCount")
    private long shopCount;

    /**
     * 会员消费次数的 TOP 3 店铺
     */
    @Field("Top3Consume")
    private List<String> top3Consume;
    /**
     * 停车次数
     */
    @Field("ParkCount")
    private int parkCount;
    /**
     * 偏好车场
     */
    @Field("TopPark")
    private String topPark;
    /**
     * 停车缴费使用的会员权益次数
     */
    @Field("RightsCount")
    private  int rightsCount;
    /**
     * 使用停车券张数
     */
    @Field("CouponCount")
    private int couponCount;
    /**
     * 节约停车费
     */
    @Field("DiscountAmount")
    private Double discountAmount;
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

    public long getRegisterDay() {
        return registerDay;
    }

    public void setRegisterDay(long registerDay) {
        this.registerDay = registerDay;
    }

    public long getRegisterYear() {
        return registerYear;
    }

    public void setRegisterYear(long registerYear) {
        this.registerYear = registerYear;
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
