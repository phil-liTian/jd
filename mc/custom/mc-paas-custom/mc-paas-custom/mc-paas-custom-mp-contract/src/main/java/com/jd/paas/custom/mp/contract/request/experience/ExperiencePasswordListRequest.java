package com.jd.paas.custom.mp.contract.request.experience;

import io.swagger.annotations.ApiModelProperty;

/**
 * 体验口令列表查询请求
 */
public class ExperiencePasswordListRequest extends BasePageRequest {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    private Long activityId;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }
}