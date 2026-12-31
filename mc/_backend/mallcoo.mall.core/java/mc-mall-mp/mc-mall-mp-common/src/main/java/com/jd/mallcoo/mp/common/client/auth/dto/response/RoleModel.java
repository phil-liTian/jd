package com.jd.mallcoo.mp.common.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 角色模型
 * 对应 C#: RoleModel
 */
@Data
@Accessors(chain = true)
public class RoleModel {
    
    /** 角色ID */
    private Long roleID;
    
    /** 角色名称 */
    private String roleName;
    
    /** 角色描述 */
    private String description;
    
    /** 状态 */
    private Integer status;
    
    /** 创建时间 */
    private String createTime;
}