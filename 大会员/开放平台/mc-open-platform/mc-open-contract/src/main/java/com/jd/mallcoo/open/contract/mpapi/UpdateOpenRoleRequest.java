package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class UpdateOpenRoleRequest {

    /**
     * 主键，角色ID
     */
    @NotNull
    private Long id;

    /**
     * 角色名称
     */
    @NotNull
    private String roleName;

    /**
     * 角色描述
     */
    @NotNull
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
    @NotNull
    @NotEmpty(message = "授权接口不能为空")
    private List<Long> authIdList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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
