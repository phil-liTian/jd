package com.jd.paas.custom.api.contract.request.experience;


import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 活动详细信息请求
 */
public class ExperienceActivityDetailRequest extends BaseMallIdRequest {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID", required = true)
    @NotNull(message = "活动ID不能为空")
    private Long activityId;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }
}