package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-10
 */
public class MQUserLoginRequest {
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userId ;
    /**
     * 项目类型
     */
    @JsonProperty("ProjectType")
    private Long projectType ;
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private Long mallId ;
    /**
     * 手机（登录账号）
     */
    @JsonProperty("Mobile")
    private String mobile ;
    /**
     * Token
     */
    @JsonProperty("Token")
    private String token ;
    /**
     * 登录方式
     */
    @JsonProperty("LoginWay")
    private Integer loginWay ;
    /**
     * 登录时间
     */
    @JsonProperty("LoginTime")
    private String loginTime ;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getProjectType() {
        return projectType;
    }

    public void setProjectType(Long projectType) {
        this.projectType = projectType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public Integer getLoginWay() {
        return loginWay;
    }

    public void setLoginWay(Integer loginWay) {
        this.loginWay = loginWay;
    }

    public String getLoginTime() {
        return loginTime;
    }

    public void setLoginTime(String loginTime) {
        this.loginTime = loginTime;
    }
}
