package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description
 */
public class CommunityLabelRecord extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 标签Id
     */
    @Field(value = "LabelId")
    private long labelId;
    /**
     * 标签名称
     */
    @Field(value = "LabelName")
    private String labelName;
    /**
     *标签类型
     */
    @Field(value = "LabelType")
    private int labelType;
    /**
     * 1：创建者
     * 2：阅读者
     */
    @Field(value = "Type")
    private int type;
    /**
     * 标签时间
     */
    @Field(value = "LabelTime")
    private LocalDate labelTime;
    /**
     * 过期时间
     */
    @Field(value = "ExpirationTime")
    private LocalDate expirationTime;

    /**
     * 是否打bi标签
     */
    @Field(value = "hasHitBILabel")
    private boolean hasHitBILabel;

    public boolean isHasHitBILabel() {
        return hasHitBILabel;
    }

    public void setHasHitBILabel(boolean hasHitBILabel) {
        this.hasHitBILabel = hasHitBILabel;
    }

    public int getLabelType() {
        return labelType;
    }

    public void setLabelType(int labelType) {
        this.labelType = labelType;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getLabelId() {
        return labelId;
    }

    public void setLabelId(long labelId) {
        this.labelId = labelId;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public LocalDate getLabelTime() {
        return labelTime;
    }

    public void setLabelTime(LocalDate labelTime) {
        this.labelTime = labelTime;
    }

    public LocalDate getExpirationTime() {
        return expirationTime;
    }

    public void setExpirationTime(LocalDate expirationTime) {
        this.expirationTime = expirationTime;
    }
}
