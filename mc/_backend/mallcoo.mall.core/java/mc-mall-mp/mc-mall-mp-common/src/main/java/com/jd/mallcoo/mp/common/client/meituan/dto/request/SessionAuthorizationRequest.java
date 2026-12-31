package com.jd.mallcoo.mp.common.client.meituan.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 会话授权请求
 * 对应 C#: SessionAuthorizationRequest
 */
@Data
@Accessors(chain = true)
public class SessionAuthorizationRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 授权码 */
    private String authCode;
    
    /** 重定向URL */
    private String redirectUrl;
}