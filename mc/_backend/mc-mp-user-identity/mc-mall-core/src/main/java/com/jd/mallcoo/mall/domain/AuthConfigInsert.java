package com.jd.mallcoo.mall.domain;

import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;

/**
 * @author damon
 * @date 2020-08-18
 */
public class AuthConfigInsert {
    /**
     * 组织类型
     */
    private AuthOrgEnum authOrganizationType;

    /**
     * 集团id/商场id
     */
    private long organizationId;

    /**
     * 集团名称/商场名称
     */
    private String organizationName;
    /**
     * 是否指定用户
     */
    private Integer hasAppointUser;
    /**
     * 指定的用户账号列表
     */
    private String appointUserName;
    /**
     * 是否闲置登出
     */
    private boolean autoLogout;

    /**
     * 闲置登出时长，单位：分。不开启闲置登出时，该字段为 null
     */
    private Integer autoLogoutMinute;

    /**
     * 是否开启二次验证
     */
    private boolean auth;

    /**
     * 二次验证类型，不开启二次验证时，该字段为 null
     */
    private AuthTypeEnum authType;

    /**
     * 是否强制修改密码
     */
    private boolean forceModifyPassword;

    /**
     * 修改密码周期，单位：天。不开启强制修改密码时，该字段为 null
     */
    private Integer modifyValidDays;

    /**
     * @param authOrganizationType 组织类型
     * @param organizationId       集团id/商场id
     * @param organizationName     集团名称/商场名称
     * @param autoLogout           是否闲置登出
     * @param autoLogoutMinute     闲置登出时长，单位：分。不开启闲置登出时，该字段为 null
     * @param auth                 是否开启二次验证
     * @param authType             二次验证类型，不开启二次验证时，该字段为 null
     * @param forceModifyPassword  是否强制修改密码
     * @param modifyValidDays      修改密码周期，单位：天。不开启强制修改密码时，该字段为 null
     */
    public AuthConfigInsert(AuthOrgEnum authOrganizationType, long organizationId, String organizationName, boolean autoLogout, Integer autoLogoutMinute, boolean auth, AuthTypeEnum authType, boolean forceModifyPassword, Integer modifyValidDays) {
        this.authOrganizationType = authOrganizationType;
        this.organizationId = organizationId;
        this.organizationName = organizationName;
        this.autoLogout = autoLogout;
        this.autoLogoutMinute = autoLogoutMinute;
        this.auth = auth;
        this.authType = authType;
        this.forceModifyPassword = forceModifyPassword;
        this.modifyValidDays = modifyValidDays;
    }

    public AuthOrgEnum getAuthOrganizationType() {
        return authOrganizationType;
    }

    public long getOrganizationId() {
        return organizationId;
    }

    public String getOrganizationName() {
        return organizationName;
    }

    public boolean isAutoLogout() {
        return autoLogout;
    }

    public Integer getAutoLogoutMinute() {
        return autoLogoutMinute;
    }

    public boolean isAuth() {
        return auth;
    }

    public AuthTypeEnum getAuthType() {
        return authType;
    }

    public boolean isForceModifyPassword() {
        return forceModifyPassword;
    }

    public Integer getModifyValidDays() {
        return modifyValidDays;
    }

    public Integer getHasAppointUser() {
        return hasAppointUser;
    }

    public void setHasAppointUser(Integer hasAppointUser) {
        this.hasAppointUser = hasAppointUser;
    }

    public String getAppointUserName() {
        return appointUserName;
    }

    public void setAppointUserName(String appointUserName) {
        this.appointUserName = appointUserName;
    }
}
