package com.jd.mallcoo.mp.common.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 权限模型
 * 对应 C#: PermissionsModel
 */
@Data
@Accessors(chain = true)
public class PermissionModel {
    
    /** 权限ID */
    private Long permissionID;
    
    /** 权限名称 */
    private String permissionName;
    
    /** 权限代码 */
    private String permissionCode;
    
    /** 父权限ID */
    private Long parentID;
    
    /** 权限类型 */
    private Integer permissionType;
    
    /** 描述 */
    private String description;
}