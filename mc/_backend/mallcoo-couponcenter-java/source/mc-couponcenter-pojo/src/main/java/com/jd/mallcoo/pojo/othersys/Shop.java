package com.jd.mallcoo.pojo.othersys;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户实体类 - 部分
 */
@Document(collection = "Shop")
public class Shop {

    /**
     * 编号
     */
    @Id
    private long id;

    /**
     * 是否有优惠
     */
    @Field("HasPromotion")
    private boolean hasPromotion;

    /**
     * 是否有团购
     */
    @Field("HasGroupon")
    private boolean hasGroupon;

    /**
     * 是否有活动
     */
    @Field("HasActivity")
    private boolean hasActivity;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public boolean getHasPromotion() {
        return hasPromotion;
    }

    public void setHasPromotion(boolean hasPromotion) {
        this.hasPromotion = hasPromotion;
    }

    public boolean getHasGroupon() {
        return hasGroupon;
    }

    public void setHasGroupon(boolean hasGroupon) {
        this.hasGroupon = hasGroupon;
    }

    public boolean getHasActivity() {
        return hasActivity;
    }

    public void setHasActivity(boolean hasActivity) {
        this.hasActivity = hasActivity;
    }
}
