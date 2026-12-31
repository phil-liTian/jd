package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 判断指定权限响应
 */
@Data
@Accessors(chain = true)
public class AppointHavePermissionResponse {
    private Boolean hasPermission;
}