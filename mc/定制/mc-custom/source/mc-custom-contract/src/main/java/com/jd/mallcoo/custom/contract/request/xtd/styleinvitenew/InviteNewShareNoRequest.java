package com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
public class InviteNewShareNoRequest extends BaseMallIDRequest {
    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     *商户&券ID
     */
    @JsonProperty(value = "ActivityCouponId")
    @ApiModelProperty(value = "活动ID",name = "ActivityCouponId")
    private long activityCouponId;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getActivityCouponId() {
        return activityCouponId;
    }

    public void setActivityCouponId(long activityCouponId) {
        this.activityCouponId = activityCouponId;
    }
}
