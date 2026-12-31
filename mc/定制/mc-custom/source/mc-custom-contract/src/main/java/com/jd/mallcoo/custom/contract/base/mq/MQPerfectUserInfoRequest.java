package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-14
 */
public class MQPerfectUserInfoRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId ;

    /**
     * 是否完善了必填字段
     */
    @JsonProperty("IsPerfectMustField")
    private Boolean hasPerfectMustField;

    /**
     * 是否完善了所有字段
     */
    @JsonProperty("IsPerfectAllField")
    private Boolean hasPerfectAllField;

    /**
     * 是否来自开卡
     */
    @JsonProperty("IsFromOpenCard")
    private Boolean hasFromOpenCard;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public Boolean getHasPerfectMustField() {
        return hasPerfectMustField;
    }

    public void setHasPerfectMustField(Boolean hasPerfectMustField) {
        this.hasPerfectMustField = hasPerfectMustField;
    }

    public Boolean getHasPerfectAllField() {
        return hasPerfectAllField;
    }

    public void setHasPerfectAllField(Boolean hasPerfectAllField) {
        this.hasPerfectAllField = hasPerfectAllField;
    }

    public Boolean getHasFromOpenCard() {
        return hasFromOpenCard;
    }

    public void setHasFromOpenCard(Boolean hasFromOpenCard) {
        this.hasFromOpenCard = hasFromOpenCard;
    }
}
