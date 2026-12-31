package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据权限名获取用户名列表请求
 */
@Data
@Accessors(chain = true)
public class GetNameListByPermissionNameRequest {
    private String permissionList;
    private Integer siteId;
}