package com.jd.mallcoo.custom.contract.request.th.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */
public class ActivityRequest extends BaseMallIDRequest {
    /**
     * 活动id
     */
    @JsonProperty("ActivityPutId")
    @ApiModelProperty(value = "活动投放id",name = "ActivityPutId")
    private  long activityPutId;


    public long getActivityPutId() {
        return activityPutId;
    }

    public void setActivityPutId(long activityPutId) {
        this.activityPutId = activityPutId;
    }
}
