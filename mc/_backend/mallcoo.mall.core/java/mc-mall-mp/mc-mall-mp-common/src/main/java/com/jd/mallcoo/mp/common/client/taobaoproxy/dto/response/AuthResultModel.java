package com.jd.mallcoo.mp.common.client.taobaoproxy.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 授权结果模型
 * 对应 C#: AuthResult
 */
@Data
@Accessors(chain = true)
public class AuthResultModel {
    
    /** 授权ID */
    private Long authID;
    
    /** 访问令牌 */
    private String accessToken;
    
    /** 刷新令牌 */
    private String refreshToken;
    
    /** 过期时间 */
    private String expireTime;
}