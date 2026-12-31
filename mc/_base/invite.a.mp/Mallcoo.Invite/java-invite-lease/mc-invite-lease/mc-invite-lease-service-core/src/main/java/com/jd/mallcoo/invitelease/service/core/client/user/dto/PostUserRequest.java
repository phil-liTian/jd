package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class PostUserRequest {

    @JsonProperty("MallID")
    private Long mallID ;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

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
