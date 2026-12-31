package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 判断指定权限请求
 */
@Data
@Accessors(chain = true)
public class AppointHavePermissionRequest {
    private Long userId;
    private String permissionName;
    private Integer siteId;
}