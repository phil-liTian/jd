package com.jd.mallcoo.mp.common.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * CMS用户模型
 * 对应 C#: CMSUserDTO
 */
@Data
@Accessors(chain = true)
public class CmsUserModel {
    
    /** 用户ID */
    private Long id;
    
    /** 用户名 */
    private String userName;
    
    /** 真实姓名 */
    private String realName;
    
    /** 手机号 */
    private String mobile;
    
    /** 邮箱 */
    private String email;
    
    /** 状态 */
    private Integer status;
    
    /** 角色ID */
    private Long roleID;
    
    /** 角色名称 */
    private String roleName;
    
    /** 创建时间 */
    private String createTime;
    
    /** 最后登录时间 */
    private String lastLoginTime;
}