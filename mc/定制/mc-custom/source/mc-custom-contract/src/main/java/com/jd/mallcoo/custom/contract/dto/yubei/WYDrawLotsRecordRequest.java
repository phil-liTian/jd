package com.jd.mallcoo.custom.contract.dto.yubei;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class WYDrawLotsRecordRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户ID")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
