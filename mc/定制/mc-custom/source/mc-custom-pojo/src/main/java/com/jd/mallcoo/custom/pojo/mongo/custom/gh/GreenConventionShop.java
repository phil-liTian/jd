package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-11-13
 */
@Document(collection = "GHGreenConventionShop")
public class GreenConventionShop extends BaseIDEntity {
    /**
     * 商户id
     */
    @Field("ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @Field("ShopCode")
    private String shopCode;
    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;
    /**
     * ”0”(停⽤), “1”(启⽤)
     */
    @Field("Status")
    private int  status;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
