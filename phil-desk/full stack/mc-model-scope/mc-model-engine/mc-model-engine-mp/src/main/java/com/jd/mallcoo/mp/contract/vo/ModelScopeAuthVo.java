package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/** ModelScope 用户权限。 */
public class ModelScopeAuthVo extends BaseDTO {
    @Schema(description = "权限记录ID")
    private Long id;
    @Schema(description = "用户名")
    private String username;
    @Schema(description = "独立权限集合")
    private List<ModelScopePermission> permissions;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public List<ModelScopePermission> getPermissions() { return permissions; }
    public void setPermissions(List<ModelScopePermission> permissions) { this.permissions = permissions; }
}
