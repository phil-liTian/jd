package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/9/2
 */
@Document(collection = "THNationalCategoryBannerRecord")
public class NationalCategoryBannerRecord extends BaseStringEntity {
    /**
     * 分类id
     */
    @Field("CategoryId")
    private  long categoryId;
    /**
     * 轮播ID
     */
    @Field("BannerId")
    private long bannerId;

    /**
     * 用户Id
     */
    @Field("UserId")
    private long userId;
    /**
     * openid
     */
    @Field("MiniOpenId")
    private String miniOpenId;

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public long getBannerId() {
        return bannerId;
    }

    public void setBannerId(long bannerId) {
        this.bannerId = bannerId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }
}
