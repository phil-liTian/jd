package com.jd.mallcoo.custom.contract.dto.jibao;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class ReceivePointsRequest extends BaseUserIdRequest {
    private Integer taskType;

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }
}
