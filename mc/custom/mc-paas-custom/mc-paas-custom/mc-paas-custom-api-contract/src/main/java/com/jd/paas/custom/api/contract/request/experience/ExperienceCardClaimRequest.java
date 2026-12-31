package com.jd.paas.custom.api.contract.request.experience;


import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 体验卡兑换请求
 */
public class ExperienceCardClaimRequest extends BaseMallIdRequest {

    /**
     * 兑换口令
     */
    @NotBlank(message = "兑换口令不能为空")
    @ApiModelProperty(value = "兑换口令", required = true)
    private String password;

    /**
     * 活动ID
     */
    @NotNull(message = "活动ID不能为空")
    @ApiModelProperty(value = "活动ID", required = true)
    private Long activityId;

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }
}