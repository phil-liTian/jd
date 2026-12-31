package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class UpdateAppKeyRequest {

    @NotBlank
    private String appId;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

}
