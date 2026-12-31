package com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 授权请求
 * 对应 C#: AuthRequest
 */
@Data
@Accessors(chain = true)
public class AuthRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 授权码 */
    private String code;
}