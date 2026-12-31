package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/** ModelScope 权限分页查询请求。 */
public class ModelScopeAuthPageListRequest extends BasePageRequest {
    /** 用户名关键字。 */
    @Schema(description = "用户名关键字")
    private String username;

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }
}
