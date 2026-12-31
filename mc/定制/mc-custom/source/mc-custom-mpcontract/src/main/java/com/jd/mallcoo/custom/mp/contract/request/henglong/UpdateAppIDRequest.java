package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateAppIDRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "APPID")
    private String appID;

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }
}
