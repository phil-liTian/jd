package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取应用授权请求
 * 对应 C#: GetAppAuthRequest
 */
@Data
@Accessors(chain = true)
public class GetAppAuthRequest {
    
    /** 授权ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用类型 */
    private Integer appType;
}
