package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 检查是否为超级管理员请求
 * 对应 C#: IsSuperModelAdmin 参数
 */
@Data
@Accessors(chain = true)
public class IsSuperModelAdminRequest {
    
    /** 用户ID */
    private Long userid;
    
    /** 角色ID */
    private Long rid;
}