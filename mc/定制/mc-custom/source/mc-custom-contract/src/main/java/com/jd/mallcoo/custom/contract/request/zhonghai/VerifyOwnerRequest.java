package com.jd.mallcoo.custom.contract.request.zhonghai;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-29
 */
public class VerifyOwnerRequest extends BaseMallIDRequest {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 验证码
     */
    @JsonProperty("Code")
    private String code;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
