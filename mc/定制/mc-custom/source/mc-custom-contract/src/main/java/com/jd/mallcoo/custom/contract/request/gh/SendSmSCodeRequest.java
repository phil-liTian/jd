package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
public class SendSmSCodeRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
