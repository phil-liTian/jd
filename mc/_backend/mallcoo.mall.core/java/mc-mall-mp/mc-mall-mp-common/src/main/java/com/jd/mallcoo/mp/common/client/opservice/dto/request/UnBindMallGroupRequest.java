package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 解绑商场组请求
 * 对应 C#: UnBindMallGroupRequest
 */
@Data
@Accessors(chain = true)
public class UnBindMallGroupRequest {
    
    /** 商场组ID */
    private Long mallGroupID;
    
    /** 应用ID */
    private String appId;
    
    /** 用户ID */
    private Long userId;
    
    /** 用户名 */
    private String userName;
}
