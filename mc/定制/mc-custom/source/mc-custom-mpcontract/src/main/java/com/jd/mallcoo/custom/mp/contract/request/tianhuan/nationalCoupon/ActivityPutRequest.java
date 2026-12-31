package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-08-20
 */
public class ActivityPutRequest extends BaseMallIDRequest {

    /**
     * 分类id
     */
    @JsonProperty(value = "CategoryId")
    private long categoryId;
    /**
     * 活动id
     */
    @JsonProperty(value = "ActivityId")
    private  long activityId;

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }
}
