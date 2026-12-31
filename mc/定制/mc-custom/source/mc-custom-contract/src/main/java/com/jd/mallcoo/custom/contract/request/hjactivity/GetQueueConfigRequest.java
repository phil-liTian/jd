package com.jd.mallcoo.custom.contract.request.hjactivity;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class GetQueueConfigRequest extends BaseMallIDRequest {

    private long updatorID;

    private String updator;

    public long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
