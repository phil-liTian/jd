package com.jd.mallcoo.custom.contract.request.tgl.vic;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;


public class QueryGetMallCardRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
