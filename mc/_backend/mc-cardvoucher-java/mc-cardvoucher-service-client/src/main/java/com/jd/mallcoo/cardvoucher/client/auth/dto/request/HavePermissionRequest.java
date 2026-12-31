package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 判断是否有权限请求
 */
@Data
@Accessors(chain = true)
public class HavePermissionRequest {
    private String permissionName;
    private Integer siteId;
}