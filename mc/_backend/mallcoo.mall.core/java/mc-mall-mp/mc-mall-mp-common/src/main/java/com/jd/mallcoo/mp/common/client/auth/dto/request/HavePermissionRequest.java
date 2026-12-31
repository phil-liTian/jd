package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 检查权限请求
 * 对应 C#: HavePermission 参数
 */
@Data
@Accessors(chain = true)
public class HavePermissionRequest {
    
    /** 权限名称（逗号分隔） */
    private String permission;
    
    /** 站点ID */
    private Integer siteID;
}