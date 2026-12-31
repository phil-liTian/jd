package com.jd.mallcoo.tuan.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 会员卡优惠对象
 */
public class MallCardDiscountObj {

    /**
     * 会员等级Id
     */
    @Field("Id")
    private long id;

    /**
     * 会员等级名称
     */
    @Field("Name")
    private String name;

    /**
     * 市场价
     */
    @Field("Price")
    private BigDecimal price;

    /**
     * 需支付积分
     */
    @Field("PayScore")
    private long payScore;

    /**
     * 需支付金额
     */
    @Field("PayAmount")
    private BigDecimal payAmount;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public long getPayScore() {
        return payScore;
    }

    public void setPayScore(long payScore) {
        this.payScore = payScore;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }
}