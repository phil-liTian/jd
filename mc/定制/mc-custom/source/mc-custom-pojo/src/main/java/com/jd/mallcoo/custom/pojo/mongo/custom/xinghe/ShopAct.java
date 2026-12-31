package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 * 缓存商户团购数据
 */
@Document(collection = "XingHeShopAct")
public class ShopAct extends BaseMallIdEntity {

    /**
     * 商户id
     */
    @Field(value = "ShopId")
    private long shopId;
    /**
     * 类型
     * 1:团购
     */
    @Field(value = "Type")
    private int type;
    /**
     * 数据
     *空表示没有数据
     */
    @Field(value = "ActData")
    private String actData;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getActData() {
        return actData;
    }

    public void setActData(String actData) {
        this.actData = actData;
    }
}
