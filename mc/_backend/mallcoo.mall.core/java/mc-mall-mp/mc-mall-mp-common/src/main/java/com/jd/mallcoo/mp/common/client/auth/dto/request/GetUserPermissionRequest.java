package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取用户权限请求
 * 对应 C#: GetUserPermission 参数
 */
@Data
@Accessors(chain = true)
public class GetUserPermissionRequest {
    
    /** 站点ID */
    private Integer siteID;
}