package com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class ShareRecordCountRequest extends BaseMallIDRequest {
    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    @JsonProperty("ActivityId")
    private long activityId;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }
}
