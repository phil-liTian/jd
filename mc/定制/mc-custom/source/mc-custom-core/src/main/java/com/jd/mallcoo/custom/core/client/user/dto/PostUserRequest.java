package com.jd.mallcoo.custom.core.client.user.dto;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostUserRequest extends BaseMallIDRequest {
    private UserPostCModel UserPostCModel;
    private String UserInfo;

    public com.jd.mallcoo.custom.core.client.user.dto.UserPostCModel getUserPostCModel() {
        return UserPostCModel;
    }

    public void setUserPostCModel(com.jd.mallcoo.custom.core.client.user.dto.UserPostCModel userPostCModel) {
        UserPostCModel = userPostCModel;
    }

    public String getUserInfo() {
        return UserInfo;
    }

    public void setUserInfo(String userInfo) {
        UserInfo = userInfo;
    }
}
