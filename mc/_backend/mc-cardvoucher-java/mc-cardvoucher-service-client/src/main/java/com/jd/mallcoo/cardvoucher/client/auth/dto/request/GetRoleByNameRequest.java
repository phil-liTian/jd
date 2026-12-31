package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据名称获取角色请求
 */
@Data
@Accessors(chain = true)
public class GetRoleByNameRequest {
    private String roleName;
}