package com.jd.mallcoo.custom.contract.request.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-06-17
 */
public class BindMemberRequest  extends BaseMallIDRequest {

    /**
     * authCode
     */
    @JsonProperty("AuthCode")
    private String authCode;
    /**
     * 回调地址
     */
    @JsonProperty("RedirectUri")
    private String redirectUri;

    public String getAuthCode() {
        return authCode;
    }

    public void setAuthCode(String authCode) {
        this.authCode = authCode;
    }

    public String getRedirectUri() {
        return redirectUri;
    }

    public void setRedirectUri(String redirectUri) {
        this.redirectUri = redirectUri;
    }
}
