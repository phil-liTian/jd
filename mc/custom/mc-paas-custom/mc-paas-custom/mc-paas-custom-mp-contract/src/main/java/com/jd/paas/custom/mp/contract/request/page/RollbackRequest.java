package com.jd.paas.custom.mp.contract.request.page;


import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;

public class RollbackRequest extends GetByIdAndMallIdRequest {
    private String logId;

    public String getLogId() {
        return logId;
    }

    public void setLogId(String logId) {
        this.logId = logId;
    }
}
