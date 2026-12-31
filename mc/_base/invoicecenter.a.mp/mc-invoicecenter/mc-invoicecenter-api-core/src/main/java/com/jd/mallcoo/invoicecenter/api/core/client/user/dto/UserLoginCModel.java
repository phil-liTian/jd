package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class UserLoginCModel {
    private Long UID;

    private Long MallID;

    private String Token;

    private Long ProjectType;

    private String Mobile;

    public Long getUID() {
        return UID;
    }

    public void setUID(Long UID) {
        this.UID = UID;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getToken() {
        return Token;
    }

    public void setToken(String token) {
        Token = token;
    }

    public Long getProjectType() {
        return ProjectType;
    }

    public void setProjectType(Long projectType) {
        ProjectType = projectType;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }
}
