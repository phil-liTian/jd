package com.jd.mallcoo.custom.contract.dto.tianhuan;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class CheckPointRequest extends BaseUserIdRequest {
    private String pointId;
    private String[] split = null;

    private void split() {
        split = pointId.split("\\|");
    }


    public Long getStepId() {
        return Long.valueOf(split[1]);
    }


    public Long getActiveId() {
        return Long.valueOf(split[0]);
    }


    public String getPointId() {
        return split[2];
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
        split();
    }
}
