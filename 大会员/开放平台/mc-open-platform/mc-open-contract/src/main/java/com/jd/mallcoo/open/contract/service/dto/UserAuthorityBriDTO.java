package com.jd.mallcoo.open.contract.service.dto;

public class UserAuthorityBriDTO {

    /**
     * 项目ID
     */
    public long mallId;

    /**
     * 用户ID
     */
    public long userId;

    /**
     * 开发者ID
     */
    public long devId;

    /**
     * 是否已经授权
     */
    public boolean isAuth;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public boolean getIsAuth() {
        return isAuth;
    }

    public void setIsAuth(boolean auth) {
        isAuth = auth;
    }
}
