package com.jd.mallcoo.custom.contract.request.CBJT;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-10-17
 */
public class EncryptionMobileRequest {
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    @ApiModelProperty(name = "Mobile",value = "手机号")
    public String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
