package com.jd.mallcoo.custom.pojo.mongo.custom.xadyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;
@Document(collection = "XADYCTongShouShop")
public class XADYCTongShouShop extends BaseMallIdEntity {
    @Field("ShopIds")
    private List<Long> shopIds;

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
