package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public class NationalActivityPutListRequest extends BaseMallIDRequest {
    /**
     * 分类id
     */
    @JsonProperty(value = "CategoryId")
    private long categoryId;
    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    private String activityName;

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }
}
