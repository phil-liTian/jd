package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class QrCodeTaskRequest extends BaseUserIdRequest {
    private Long taskId;
    private String pointId;

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }
}
