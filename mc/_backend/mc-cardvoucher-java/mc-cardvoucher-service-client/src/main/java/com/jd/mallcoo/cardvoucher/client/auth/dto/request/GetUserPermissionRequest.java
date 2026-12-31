package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取用户权限请求
 */
@Data
@Accessors(chain = true)
public class GetUserPermissionRequest {
    private Integer siteId;
}