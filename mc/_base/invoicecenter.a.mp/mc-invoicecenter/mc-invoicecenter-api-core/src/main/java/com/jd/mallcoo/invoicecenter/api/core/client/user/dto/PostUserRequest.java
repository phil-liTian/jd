package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostUserRequest extends BaseMallIDRequest {
    private UserPostCModel UserPostCModel;
    private String UserInfo;

    public UserPostCModel getUserPostCModel() {
        return UserPostCModel;
    }

    public void setUserPostCModel(UserPostCModel userPostCModel) {
        UserPostCModel = userPostCModel;
    }

    public String getUserInfo() {
        return UserInfo;
    }

    public void setUserInfo(String userInfo) {
        UserInfo = userInfo;
    }
}
