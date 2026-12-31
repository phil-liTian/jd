package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.validation.constraints.Min;

/**
 * 还原角色版本请求参数类
 *
 * @Date: 2026/10/08
 */
@Data
public class RestoreRoleVersionRequest {

    /**
     * 前端看到的角色当前版本号，用于乐观锁校验；不传时以服务端当前版本为准
     */
    @Min(value = 0, message = "版本号不能小于0")
    private Integer expectedVersion;
}
