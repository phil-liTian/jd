package com.jd.mallcoo.open.contract.mpapi.dto;

/**
 * @author zhangzhiheng19
 */
public class BaseAppTypeOpenRoleDTO {

    /**
     * 主键，权限分类ID
     */
    private long id;

    /**
     * 基础应用类型id
     */
    private long appTypeId;

    /**
     * 角色id
     */
    private long roleId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getAppTypeId() {
        return appTypeId;
    }

    public void setAppTypeId(long appTypeId) {
        this.appTypeId = appTypeId;
    }

    public long getRoleId() {
        return roleId;
    }

    public void setRoleId(long roleId) {
        this.roleId = roleId;
    }

}
