package com.jd.mallcoo.custom.core.client.user.dto;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 * 获取积分清零计划
 */
public class UserExpiredBonusPlanRequest {
    private long mallId;

    private long userId;

    private LocalDateTime clearTime;

    private  Integer clearPlanType;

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

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public Integer getClearPlanType() {
        return clearPlanType;
    }

    public void setClearPlanType(Integer clearPlanType) {
        this.clearPlanType = clearPlanType;
    }
}
