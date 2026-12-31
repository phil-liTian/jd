package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 登出请求
 * 对应 C#: Logout 参数
 */
@Data
@Accessors(chain = true)
public class LogoutRequest {
    
    /** 用户ID */
    private Long userId;
}