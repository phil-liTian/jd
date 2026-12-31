package com.jd.mallcoo.open.contract.mpapi.dto;

/**
 * @author zhangzhiheng19
 */
public class OpenRoleAuthorityDTO {

    /**
     * 主键ID
     */
    private long id;

    /**
     * 角色id
     */
    private long roleId;

    /**
     * 接口权限id
     */
    private long authId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getRoleId() {
        return roleId;
    }

    public void setRoleId(long roleId) {
        this.roleId = roleId;
    }

    public long getAuthId() {
        return authId;
    }

    public void setAuthId(long authId) {
        this.authId = authId;
    }
}
