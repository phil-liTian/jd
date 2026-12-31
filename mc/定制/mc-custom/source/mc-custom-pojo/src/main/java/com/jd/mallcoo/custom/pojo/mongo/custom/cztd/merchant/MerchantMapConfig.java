package com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户地图配置
 */
@Document(collection = "CZTDMerchantMapConfig")
public class MerchantMapConfig extends BaseMallIdEntity {

    /**
     * A版本名称
     */
    @Field("VersionNameA")
    private String versionNameA;

    /**
     * B版本名称
     */
    @Field("VersionNameB")
    private String versionNameB;

    /**
     * A版本落位图片URL
     * 白
     */
    @Field("ImageUrlA")
    private String imageUrlA;

    /**
     * B版本落位图片URL
     * 黑
     */
    @Field("ImageUrlB")
    private String imageUrlB;

    /**
     * A版本背景图片URL
     */
    @Field("BackgroundImageUrlA")
    private String backgroundImageUrlA;

    /**
     * B版本背景图片URL
     */
    @Field("BackgroundImageUrlB")
    private String backgroundImageUrlB;

    public String getVersionNameA() {
        return versionNameA;
    }

    public void setVersionNameA(String versionNameA) {
        this.versionNameA = versionNameA;
    }

    public String getVersionNameB() {
        return versionNameB;
    }

    public void setVersionNameB(String versionNameB) {
        this.versionNameB = versionNameB;
    }

    public String getImageUrlA() {
        return imageUrlA;
    }

    public void setImageUrlA(String imageUrlA) {
        this.imageUrlA = imageUrlA;
    }

    public String getImageUrlB() {
        return imageUrlB;
    }

    public void setImageUrlB(String imageUrlB) {
        this.imageUrlB = imageUrlB;
    }

    public String getBackgroundImageUrlA() {
        return backgroundImageUrlA;
    }

    public void setBackgroundImageUrlA(String backgroundImageUrlA) {
        this.backgroundImageUrlA = backgroundImageUrlA;
    }

    public String getBackgroundImageUrlB() {
        return backgroundImageUrlB;
    }

    public void setBackgroundImageUrlB(String backgroundImageUrlB) {
        this.backgroundImageUrlB = backgroundImageUrlB;
    }
}