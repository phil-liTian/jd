package com.jd.mallcoo.settlement.pojo.othersystem;

import java.time.LocalDateTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 积分换礼表
 */
@Document(collection = "GiftInfo")
public class GiftInfo {

    /**
     * 主键ID
     */
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallId")
    private long mallId;

    /**
     * 有效开始时间
     */
    @Field("ExchangeEndTime")
    private LocalDateTime exchangeEndTime;

    /**
     * 有效结束时间
     */
    @Field("ExchangeStartTime")
    private LocalDateTime exchangeStartTime;

    /**
     * 支付金额
     */
    @Field("PayMoney")
    private double payMoney;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private long creatorID;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public double getPayMoney() {
        return payMoney;
    }

    public void setPayMoney(double payMoney) {
        this.payMoney = payMoney;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public long getCreatorID() {
        return this.creatorID;
    }

    public void setCreatorID(long creatorID) {
        this.creatorID = creatorID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
