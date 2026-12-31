package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class CreatedCirclePageRequest extends BasePageRequest {
    /**
     * 用户Id
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "用户Id(不传默认取当前登录用户)")
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
