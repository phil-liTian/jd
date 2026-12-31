package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveBounActionMappingRequest extends IdRequest {
    private Long taskId;
    private Long accountId;

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public Long getAccountId() {
        return accountId;
    }

    public void setAccountId(Long accountId) {
        this.accountId = accountId;
    }

    @Override
    protected void setValidategt0() {
        this.validategt0 = true;
    }
}
