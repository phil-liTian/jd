package com.jd.mallcoo.open.contract.openapi;

import com.fasterxml.jackson.annotation.JsonProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetMpUserByTokenRequest {

    @NotBlank
    @JsonProperty("UserToken")
    private String userToken;

    public String getUserToken() {
        return userToken;
    }

    public void setUserToken(String userToken) {
        this.userToken = userToken;
    }
}
