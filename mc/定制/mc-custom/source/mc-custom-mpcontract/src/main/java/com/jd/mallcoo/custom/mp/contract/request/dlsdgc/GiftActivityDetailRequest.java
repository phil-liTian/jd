package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GiftActivityDetailRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动ID")
    private Long activityId;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }
}
