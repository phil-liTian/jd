package com.jd.paas.custom.mp.contract.request.experience;

import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 体验活动操作请求
 */
@ApiModel("体验活动操作请求")
public class ExperienceActivityOperationRequest  implements ICustomValidate {

    @NotNull(message = "活动ID不能为空")
    @ApiModelProperty(value = "活动ID", required = true)
    private Long id;

    @NotNull(message = "活动状态不能为空")
    @ApiModelProperty(value = "活动状态：0-待发布，1-启用，2-停用，-1-删除", required = true)
    private Integer activityStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getActivityStatus() {
        return activityStatus;
    }

    public void setActivityStatus(Integer activityStatus) {
        this.activityStatus = activityStatus;
    }

    @Override
    public String validate() {
        return null;
    }
}