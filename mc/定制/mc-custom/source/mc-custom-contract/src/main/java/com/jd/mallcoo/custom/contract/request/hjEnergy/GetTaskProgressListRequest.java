package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetTaskProgressListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    @ApiModelProperty(value = "任务形式")
    private Integer taskForm;

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
    }
}
