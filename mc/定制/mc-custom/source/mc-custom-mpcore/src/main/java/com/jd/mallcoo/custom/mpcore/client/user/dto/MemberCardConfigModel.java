package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class MemberCardConfigModel {
    /**
     * 主键
     */
    @JsonProperty("ID")
    private long id;
    /**
     *  会员卡名称
      */
    @JsonProperty("Title")
    private String title;
    /**
     * 会员卡等级 [0~10 数字越大等级越高]
      */
    @JsonProperty("CardLevel")
    private Integer cardLevel;
    /**
     *  第三方卡关联代码
      */
    @JsonProperty("Code")
    private String code;
    /**
     *
     */
    @JsonProperty("Photo")
    private String photo;
    /**
     *   设为新会员等级
     */
    @JsonProperty("IsDefault")
    private boolean isDefault;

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

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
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

    public void setIsDefault(boolean isDef) {
        isDefault = isDef;
    }

}
