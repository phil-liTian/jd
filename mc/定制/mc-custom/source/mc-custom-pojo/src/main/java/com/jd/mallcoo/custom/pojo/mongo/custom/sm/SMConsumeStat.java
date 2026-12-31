package com.jd.mallcoo.custom.pojo.mongo.custom.sm;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
@Document(value = "SMConsumeStat")
public class SMConsumeStat extends BaseIDEntity {

    //MallID LONG
    //UserID LONG               #用户ID
    //UserName STRING           #会员名称
    //RegisterTime DATE         #注册时间
    //ConsumeCount LONG         #累计消费次数
    //Amount DOUBLE             #累计消费金额
    //ShopCount LONG            #消费总商户数
    //Bonus DOUBLE              #消费积分总和
    //FirstConsumeShop STRING   #首次消费店铺
    //AmountRank DOUBLE         #累计消费金额排名百分比
    //CommercialCount ARRAY     #不同业态消费次数
    //BonusExchange LONG        #积分兑换红包数量
    //GiftExchange LONG         #积分换礼次数
    //FreeParkDuration DOUBLE   #免费停车时长（小时）
    //Top3Consume ARRAY         #会员消费次数的 TOP 3 店铺
    //CreateTime DATE
    //UpdateTime DATE

    ///**
    // * 主键
    // */
    //@Id
    //@AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    //private long id;
    ///**
    // * 商场ID
    // */
    //@Field("MallID")
    //private  long mallId;
    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;
    /**
     * 用户昵称
     */
    @Field("UserName")
    private String userName;
    /**
     * 注册时间
     */
    @Field("RegisterTime")
    private LocalDateTime registerTime;
    /**
     * 累计消费次数
     */
    @Field("ConsumeCount")
    private long consumeCount;

    /**
     * 累计消费金额
     */
    @Field("Amount")
    private Double amount;
    /**
     * 消费总商户数
     */
    @Field("ShopCount")
    private long shopCount;
    /**
     * 消费积分总和
     */
    @Field("Bonus")
    private Double bonus;

    /**
     * 首次消费店铺
     */
    @Field("FirstConsumeShop")
    private String firstConsumeShop;
    /**
     * 累计消费金额排名百分比
     */
    @Field("AmountRank")
    private Double amountRank;
    /**
     * 不同业态消费次数
     */
    @Field("CommercialCount")
    private List<CommercialInfo> commercialCount;
    /**
     * 积分兑换红包数量
     */
    @Field("BonusExchange")
    private long bonusExchange;
    /**
     * 积分换礼次数
     */
    @Field("GiftExchange")
    private long giftExchange;

    /**
     * 免费停车时长（小时）
     */
    @Field("FreeParkDuration")
    private Double freeParkDuration;
    /**
     * 会员消费次数的 TOP 3 店铺
     */
    @Field("Top3Consume")
    private List<String> top3Consume;
    ///**
    // * 创建时间
    // */
    //@Field("CreateTime")
    //private LocalDateTime createTime;
    //
    ///**
    // * 更新时间
    // */
    //@Field("UpdateTime")
    //private LocalDateTime updateTime;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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

    public long getShopCount() {
        return shopCount;
    }

    public void setShopCount(long shopCount) {
        this.shopCount = shopCount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getFirstConsumeShop() {
        return firstConsumeShop;
    }

    public void setFirstConsumeShop(String firstConsumeShop) {
        this.firstConsumeShop = firstConsumeShop;
    }

    public Double getAmountRank() {
        return amountRank;
    }

    public void setAmountRank(Double amountRank) {
        this.amountRank = amountRank;
    }

    public List<CommercialInfo> getCommercialCount() {
        return commercialCount;
    }

    public void setCommercialCount(List<CommercialInfo> commercialCount) {
        this.commercialCount = commercialCount;
    }

    public long getBonusExchange() {
        return bonusExchange;
    }

    public void setBonusExchange(long bonusExchange) {
        this.bonusExchange = bonusExchange;
    }

    public long getGiftExchange() {
        return giftExchange;
    }

    public void setGiftExchange(long giftExchange) {
        this.giftExchange = giftExchange;
    }

    public Double getFreeParkDuration() {
        return freeParkDuration;
    }

    public void setFreeParkDuration(Double freeParkDuration) {
        this.freeParkDuration = freeParkDuration;
    }

    public List<String> getTop3Consume() {
        return top3Consume;
    }

    public void setTop3Consume(List<String> top3Consume) {
        this.top3Consume = top3Consume;
    }

    //public LocalDateTime getCreateTime() {
    //    return createTime;
    //}
    //
    //public void setCreateTime(LocalDateTime createTime) {
    //    this.createTime = createTime;
    //}
    //
    //public LocalDateTime getUpdateTime() {
    //    return updateTime;
    //}
    //
    //public void setUpdateTime(LocalDateTime updateTime) {
    //    this.updateTime = updateTime;
    //}
}
