package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class OpenRoleDetailDTO {

    /**
     * 主键，角色ID
     */
    private long id;

    /**
     * 角色名称
     */
    private String roleName;

    /**
     * 角色描述
     */
    private String roleDesc;

    /**
     * 排序字段、权重
     */
    private int rank;

    /**
     * 角色状态
     */
    private int state;

    /**
     * 接口权限列表
     */
    private List<Long> authIdList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getRoleName() {
        return roleName;
    }

    public void setRoleName(String roleName) {
        this.roleName = roleName;
    }

    public String getRoleDesc() {
        return roleDesc;
    }

    public void setRoleDesc(String roleDesc) {
        this.roleDesc = roleDesc;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public List<Long> getAuthIdList() {
        return authIdList;
    }

    public void setAuthIdList(List<Long> authIdList) {
        this.authIdList = authIdList;
    }
}
