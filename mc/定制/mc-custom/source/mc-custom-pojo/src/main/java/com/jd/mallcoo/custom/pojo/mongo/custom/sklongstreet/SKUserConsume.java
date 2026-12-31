package com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
@Document(collection = "SKUserConsume")
public class SKUserConsume extends BaseMallIdEntity {
    @Field("UserId")
    private Long userid;
    @Field("Mobile")
    private String mobile;
    @Field("ShopId")
    private Long shopId;
    @Field("ShopCode")
    private String shopCode;
    @Field("RefId")
    private String refId;
    @Field("Amount")
    private Double amount;
    @Field("TradTime")
    private LocalDateTime tradTime;

    public Long getUserid() {
        return userid;
    }

    public void setUserid(Long userid) {
        this.userid = userid;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public LocalDateTime getTradTime() {
        return tradTime;
    }

    public void setTradTime(LocalDateTime tradTime) {
        this.tradTime = tradTime;
    }
}
