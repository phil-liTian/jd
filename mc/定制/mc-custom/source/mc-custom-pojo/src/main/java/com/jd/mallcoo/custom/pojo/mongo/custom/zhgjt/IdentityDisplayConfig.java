package com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 身份展示配置实体
 *
 * 存储每个商场配置的需要在前端展示的身份类型信息。
 * 包括：身份类型编码、名称、是否展示、跳转链接、展示权重。
 *
 * @author mallcoo
 */
@Document(collection = "IdentityDisplayConfig")
public class IdentityDisplayConfig extends BaseMallIdEntity {

    /** 身份类型编码 */
    @Field(value = "IdentityTypeCode")
    private String identityTypeCode;

    /** 身份类型名称 */
    @Field(value = "IdentityTypeName")
    private String identityTypeName;

    /** 是否展示 */
    @Field(value = "IsDisplay")
    private Boolean isDisplay;

    /** 跳转链接（非必填） */
    @Field(value = "JumpLink")
    private String jumpLink;

    /** 跳转链接系统ID（配合链接组件使用，非必填） */
    @Field(value = "JumpSysId")
    private String jumpSysId;

    /** Icon图标（非必填） */
    @Field(value = "Icon")
    private String icon;

    /** 展示权重（数字越小越靠前） */
    @Field(value = "DisplayWeight")
    private Integer displayWeight;

    /** 配置时间 */
    @Field(value = "ConfigTime")
    private LocalDateTime configTime;

    public String getIdentityTypeCode() { return identityTypeCode; }
    public void setIdentityTypeCode(String identityTypeCode) { this.identityTypeCode = identityTypeCode; }
    public String getIdentityTypeName() { return identityTypeName; }
    public void setIdentityTypeName(String identityTypeName) { this.identityTypeName = identityTypeName; }
    public Boolean getIsDisplay() { return isDisplay; }
    public void setIsDisplay(Boolean isDisplay) { this.isDisplay = isDisplay; }
    public String getJumpLink() { return jumpLink; }
    public void setJumpLink(String jumpLink) { this.jumpLink = jumpLink; }
    public String getJumpSysId() { return jumpSysId; }
    public void setJumpSysId(String jumpSysId) { this.jumpSysId = jumpSysId; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getDisplayWeight() { return displayWeight; }
    public void setDisplayWeight(Integer displayWeight) { this.displayWeight = displayWeight; }
    public LocalDateTime getConfigTime() { return configTime; }
    public void setConfigTime(LocalDateTime configTime) { this.configTime = configTime; }
}
