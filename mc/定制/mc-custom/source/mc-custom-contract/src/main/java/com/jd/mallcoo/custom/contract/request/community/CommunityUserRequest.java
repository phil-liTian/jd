package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class CommunityUserRequest extends BaseMallIDRequest {
    /**
     *用户ID(可空，不传则取当前登录用户)
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "用户ID(可空，不传则取当前登录用户)")
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
