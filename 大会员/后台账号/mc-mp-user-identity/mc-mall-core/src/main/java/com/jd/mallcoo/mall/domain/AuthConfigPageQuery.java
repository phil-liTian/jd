package com.jd.mallcoo.mall.domain;

import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;

import java.util.List;

public class AuthConfigPageQuery {
    private final AuthOrgEnum authOrgType;
    private final Long organizationId;
    private final String organizationName;
    private final Boolean isAutoLogout;
    private final Boolean isAuth;
    private final AuthTypeEnum authType;
    private final List<Long> groupIds;
    private final List<Long> mallIds;
    private final int pageIndex;
    private final int pageSize;

    /**
     * @param authOrgType      组织类型
     * @param organizationId   组织ID
     * @param organizationName 组织名称
     * @param isAutoLogout     是否开启闲置登出
     * @param isAuth           是否开启二次验证
     * @param authType         二次验证类型
     * @param groupIds         当前登录用户拥有的集团id集合
     * @param mallIds          当前登录用户拥有的商场id集合
     * @param pageIndex        页码
     * @param pageSize         每页大小
     */
    public AuthConfigPageQuery(AuthOrgEnum authOrgType, Long organizationId, String organizationName, Boolean isAutoLogout, Boolean isAuth, AuthTypeEnum authType, List<Long> groupIds, List<Long> mallIds, int pageIndex, int pageSize) {
        this.authOrgType = authOrgType;
        this.organizationId = organizationId;
        this.organizationName = organizationName;
        this.isAutoLogout = isAutoLogout;
        this.isAuth = isAuth;
        this.authType = authType;
        this.groupIds = groupIds;
        this.mallIds = mallIds;
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
    }

    public AuthOrgEnum getAuthOrgType() {
        return authOrgType;
    }

    public Long getOrganizationId() {
        return organizationId;
    }

    public String getOrganizationName() {
        return organizationName;
    }

    public Boolean getAutoLogout() {
        return isAutoLogout;
    }

    public Boolean getAuth() {
        return isAuth;
    }

    public AuthTypeEnum getAuthType() {
        return authType;
    }

    public List<Long> getGroupIds() {
        return groupIds;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }
}
