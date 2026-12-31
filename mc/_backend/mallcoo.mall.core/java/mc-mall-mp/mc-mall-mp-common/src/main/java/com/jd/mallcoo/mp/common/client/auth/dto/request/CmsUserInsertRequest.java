package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 插入CMS用户请求
 * 对应 C#: CmsUserInsert 参数
 */
@Data
@Accessors(chain = true)
public class CmsUserInsertRequest {
    
    /** 用户ID */
    private Long id;
    
    /** 用户名 */
    private String userName;
    
    /** 密码 */
    private String password;
    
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
}