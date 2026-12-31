package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 保存应用配置请求
 * 对应 C#: SaveAppConfigRequest
 */
@Data
@Accessors(chain = true)
public class SaveAppConfigRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** ID */
    private Long id;
    
    /** 应用ID */
    private String appId;
    
    /** 应用名称 */
    private String appName;
    
    /** 应用类型 */
    private Integer appType;
    
    /** 配置键 */
    private String configKey;
    
    /** 配置值 */
    private String configValue;
    
    /** 更新人 */
    private String updator;
    
    /** 更新人ID */
    private Long updatorID;
}
