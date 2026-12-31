package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据名称获取角色响应
 */
@Data
@Accessors(chain = true)
public class GetRoleByNameResponse {
    private Long roleId;
    private String roleName;
    private String description;
}