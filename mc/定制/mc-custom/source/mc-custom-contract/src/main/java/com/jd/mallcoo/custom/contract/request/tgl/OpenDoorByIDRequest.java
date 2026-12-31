package com.jd.mallcoo.custom.contract.request.tgl;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class OpenDoorByIDRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "门ID")
    private String doorID;

    public String getDoorID() {
        return doorID;
    }

    public void setDoorID(String doorID) {
        this.doorID = doorID;
    }
}
