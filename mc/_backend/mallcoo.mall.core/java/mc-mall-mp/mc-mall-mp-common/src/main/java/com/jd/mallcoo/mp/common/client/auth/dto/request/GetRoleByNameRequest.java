package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据名称获取角色请求
 * 对应 C#: GetRoleByName 参数
 */
@Data
@Accessors(chain = true)
public class GetRoleByNameRequest {
    
    /** 角色名称 */
    private String roleName;
}