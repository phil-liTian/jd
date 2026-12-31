package com.jd.paas.custom.mp.contract.request.experience;

import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 体验卡下载请求
 */
@ApiModel("体验卡下载请求")
public class ExperienceCardDownloadRequest implements ICustomValidate {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID", required = true)
    private Long activityId;

    /**
     * 导出数量
     */
    @ApiModelProperty(value = "导出数量", required = true)
    private Integer count;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    @Override
    public String validate() {
        return null;
    }
}