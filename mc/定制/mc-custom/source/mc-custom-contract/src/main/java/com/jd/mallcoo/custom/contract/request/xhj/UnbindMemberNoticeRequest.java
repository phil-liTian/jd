package com.jd.mallcoo.custom.contract.request.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-06-26
 */
public class UnbindMemberNoticeRequest extends BaseMallIDRequest {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
