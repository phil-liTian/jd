package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员卡配置
 * @author mallcoo
 */
public class MemberCardConfig {

    /**
     * 主键
     */
    @Field("ID")
    private long id;

    /**
     * 会员卡名称
     */
    @Field("Title")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field("CardLevel")
    private int cardLevel;

    /**
     * 第三方卡关联代码
     */
    @Field("Code")
    private String code;

    @Field("Photo")
    private String photo;

    /**
     * 设为新会员等级
     */
    @Field("IsDefault")
    private boolean isDefault;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public boolean isDefault() {
        return isDefault;
    }

    public void setDefault(boolean aDefault) {
        isDefault = aDefault;
    }
}
