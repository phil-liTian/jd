package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.auth.ModelScopePermission;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/** 当前登录用户的 ModelScope 有效权限。 */
public class CurrentModelScopeAuthVo {
    @Schema(description = "当前用户名")
    private String username;
    @Schema(description = "是否为超级管理员")
    private boolean superAdmin;
    @Schema(description = "独立权限集合")
    private List<ModelScopePermission> permissions;

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public boolean isSuperAdmin() { return superAdmin; }
    public void setSuperAdmin(boolean superAdmin) { this.superAdmin = superAdmin; }
    public List<ModelScopePermission> getPermissions() { return permissions; }
    public void setPermissions(List<ModelScopePermission> permissions) { this.permissions = permissions; }
}
