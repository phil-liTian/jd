package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 判断是否有权限响应
 */
@Data
@Accessors(chain = true)
public class HavePermissionResponse {
    private Boolean hasPermission;
}