package com.jd.mallcoo.pojo.othersys;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户优惠表
 */
@Document(collection = "ShopPromotion")
public class ShopPromotion {

    /**
     * 商户优惠ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 优惠ID
     */
    @Field("PromotionID")
    private long promotionID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 卡券模板ID
     */
    @Field("CVRID")
    private long cvrId;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private long picmId;

    /**
     * 状态（已废弃，请不要使用）
     */
    @Deprecated
    @Field("Status")
    private int status;

    public ShopPromotion() {
        this.status = 1;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getPromotionID() {
        return this.promotionID;
    }

    public void setPromotionID(long promotionID) {
        this.promotionID = promotionID;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getCVRID() {
        return cvrId;
    }

    public void setCVRID(long cvrId) {
        this.cvrId = cvrId;
    }

    public long getPICMID() {
        return picmId;
    }

    public void setPICMID(long picmId) {
        this.picmId = picmId;
    }

    @Deprecated
    public int getStatus() {
        return status;
    }

    @Deprecated
    public void setStatus(int status) {
        this.status = status;
    }
}
