package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import org.springframework.data.mongodb.core.mapping.Field;

public class IntegralDeductionShop {
    /// <summary>
    /// 商户id
    /// </summary>
    @Field(value = "ShopId")
    private long shopId;
    /// <summary>
    /// 商户名称
    /// </summary>
    @Field(value = "ShopName")
    private String shopName;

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
}
