package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.auth.ModelScopePermission;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

import java.util.List;

/** ModelScope 权限批量保存请求。 */
public class ModelScopeAuthSaveRequest {
    @NotEmpty(message = "用户名不能为空")
    @Size(max = 100, message = "单次最多授权100个用户")
    @Schema(description = "待授权用户名列表", requiredMode = Schema.RequiredMode.REQUIRED)
    private List<@NotBlank(message = "用户名不能为空") String> usernames;

    @NotEmpty(message = "请至少选择一个权限")
    @Schema(description = "独立权限集合", requiredMode = Schema.RequiredMode.REQUIRED)
    private List<@NotNull(message = "权限不能为空") ModelScopePermission> permissions;

    public List<String> getUsernames() { return usernames; }
    public void setUsernames(List<String> usernames) { this.usernames = usernames; }
    public List<ModelScopePermission> getPermissions() { return permissions; }
    public void setPermissions(List<ModelScopePermission> permissions) { this.permissions = permissions; }
}
