package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 授权并绑定商场组请求
 * 对应 C#: AuthorizeAndBindMallGroupRequest
 */
@Data
@Accessors(chain = true)
public class AuthorizeAndBindMallGroupRequest {
    
    /** 商场组ID */
    private Long mallGroupID;
    
    /** 商场ID */
    private Long mallID;
    
    /** 授权码 */
    private String authCode;
    
    /** 用户ID */
    private Long userId;
    
    /** 用户名 */
    private String userName;
}
