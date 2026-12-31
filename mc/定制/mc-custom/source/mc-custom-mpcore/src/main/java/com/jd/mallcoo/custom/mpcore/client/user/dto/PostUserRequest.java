package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostUserRequest extends BaseMallIDRequest {
    private UserPostCModel UserPostCModel;
    private String UserInfo;

    /**
     * 1:后台
     */
    private int ModifySource;

    public int getModifySource() {
        return ModifySource;
    }

    public void setModifySource(int modifySource) {
        ModifySource = modifySource;
    }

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
