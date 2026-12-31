package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveDevConfigRequest extends IdRequest {
    private String updatePushUrl;

    public String getUpdatePushUrl() {
        return updatePushUrl;
    }

    public void setUpdatePushUrl(String updatePushUrl) {
        this.updatePushUrl = updatePushUrl;
    }
}
