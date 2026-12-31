package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取应用配置请求
 * 对应 C#: GetAppConfigsRequest
 */
@Data
@Accessors(chain = true)
public class GetAppConfigsRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用类型 */
    private String appType;
}