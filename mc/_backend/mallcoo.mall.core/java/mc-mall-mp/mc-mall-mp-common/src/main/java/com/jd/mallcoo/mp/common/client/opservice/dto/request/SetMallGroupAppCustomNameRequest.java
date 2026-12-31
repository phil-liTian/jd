package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 设置商场组应用自定义名称请求
 * 对应 C#: SetMallGroupAppCustomNameRequest
 */
@Data
@Accessors(chain = true)
public class SetMallGroupAppCustomNameRequest {
    
    /** 商场组ID */
    private Long mallGroupID;
    
    /** 应用ID */
    private String appID;
    
    /** 自定义名称 */
    private String customName;
    
    /** 用户ID */
    private Long userId;
    
    /** 用户名 */
    private String userName;
}
