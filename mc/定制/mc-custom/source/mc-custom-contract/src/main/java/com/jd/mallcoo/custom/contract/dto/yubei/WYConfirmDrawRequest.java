package com.jd.mallcoo.custom.contract.dto.yubei;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

public class WYConfirmDrawRequest extends IdRequest {

    @ApiModelProperty(value = "规格ID")
    private String specId;

    public String getSpecId() {
        return specId;
    }

    public void setSpecId(String specId) {
        this.specId = specId;
    }
}
