package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-08-09
 */
@Document(collection = "XTDGreenConventionShop")
public class GreenConventionShop extends BaseMallIdEntity {
    /**
     * 商户ID
     */
    @Field(value = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @Field(value = "ShopName")
    private String shopName;

    /**
     * 业态ID
     */
    @Field(value = "CommercialTypeID")
    private Long commercialTypeID;
    /**
     * 业态名称
     */
    @Field(value = "CommercialTypeName")
    private String commercialTypeName;
    /**
     * 介绍
     */
    @Field(value = "Introduce")
    private String introduce;
    /**
     * 状态
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 商户logo
     */
    @Field(value = "ShopLogo")
    private String shopLogo;
    /**
     * 商户图片
     */
    @Field(value = "ShopPhoto")
    private String shopPhoto;
    /**
     *权重
     */
    @Field(value = "Rank")
    private long rank;

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Long commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getIntroduce() {
        return introduce;
    }

    public void setIntroduce(String introduce) {
        this.introduce = introduce;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }
}
