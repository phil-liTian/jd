package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetTaskTypeRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "任务分类:0：全部")
    private int taskClassification;

    public int getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(int taskClassification) {
        this.taskClassification = taskClassification;
    }
}
