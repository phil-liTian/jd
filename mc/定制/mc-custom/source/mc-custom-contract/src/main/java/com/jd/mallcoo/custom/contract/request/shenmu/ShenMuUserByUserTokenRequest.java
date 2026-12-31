package com.jd.mallcoo.custom.contract.request.shenmu;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-08-10
 */
public class ShenMuUserByUserTokenRequest extends BaseMallIDRequest {
    /**
     * 神木token
     */
    @JsonProperty("ShenMuToken")
    private  String shenMuToken;

    public String getShenMuToken() {
        return shenMuToken;
    }

    public void setShenMuToken(String shenMuToken) {
        this.shenMuToken = shenMuToken;
    }
}
