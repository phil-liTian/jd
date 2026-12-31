package com.jd.mallcoo.custom.contract.request.jm;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-26
 */
public class QueryDestroyUserInfoRequest extends BaseMallIDRequest {

    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号")
    private  String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
