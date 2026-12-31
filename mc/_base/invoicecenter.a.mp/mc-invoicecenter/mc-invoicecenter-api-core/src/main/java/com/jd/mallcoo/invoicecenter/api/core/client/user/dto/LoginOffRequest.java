package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-06-07
 */
public class LoginOffRequest {
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId ;

    /**
     * 微信openid
     */
    @JsonProperty("OpenID")
    private String openId ;

    /**
     * 微信小程序openid
     */
    @JsonProperty("MiniOpenID")
    private String miniOpenId;

    /**
     * MallID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     *  0：注销，1:删除，
     */
    @JsonProperty("LoginOffType")
    private int loginOffType ;

    /**
     * 用户注销方式
     */
    @JsonProperty("UserLoginOffWays")
    private Integer userLoginOffWays ;

    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks ;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getLoginOffType() {
        return loginOffType;
    }

    public void setLoginOffType(int loginOffType) {
        this.loginOffType = loginOffType;
    }

    public Integer getUserLoginOffWays() {
        return userLoginOffWays;
    }

    public void setUserLoginOffWays(Integer userLoginOffWays) {
        this.userLoginOffWays = userLoginOffWays;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
