package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.contract.base.WeChatStepRequest;

public class UpdateWeChatStepRequest extends WeChatStepRequest {
    private Long taskId;

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }
}
