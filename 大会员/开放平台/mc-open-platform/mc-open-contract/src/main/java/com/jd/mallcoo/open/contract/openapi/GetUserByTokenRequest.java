package com.jd.mallcoo.open.contract.openapi;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetUserByTokenRequest {

    @NotBlank
    private String userToken;

    public String getUserToken() {
        return userToken;
    }

    public void setUserToken(String userToken) {
        this.userToken = userToken;
    }
}
