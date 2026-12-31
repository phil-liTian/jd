package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;

import java.util.List;

/** ModelScope 权限批量删除请求。 */
public class ModelScopeAuthDeleteRequest {
    /** 待撤销权限的用户名列表。 */
    @NotEmpty(message = "用户名不能为空")
    @Size(max = 100, message = "单次最多撤销100个用户")
    @Schema(description = "待撤销权限的用户名列表", requiredMode = Schema.RequiredMode.REQUIRED)
    private List<@NotBlank(message = "用户名不能为空") String> usernames;

    public List<String> getUsernames() {
        return usernames;
    }

    public void setUsernames(List<String> usernames) {
        this.usernames = usernames;
    }
}
