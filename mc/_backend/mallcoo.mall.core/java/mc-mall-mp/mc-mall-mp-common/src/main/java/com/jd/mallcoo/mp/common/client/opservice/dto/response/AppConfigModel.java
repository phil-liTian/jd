package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 应用配置模型
 * 对应 C#: AppConfigModel / YunShanFuAppConfigDto
 */
@Data
@Accessors(chain = true)
public class AppConfigModel {
    
    /** ID */
    private Long id;
    
    /** 应用ID */
    private String appId;
    
    /** 应用名称 */
    private String appName;
    
    /** 配置键 */
    private String configKey;
    
    /** 配置值 */
    private String configValue;
    
    /** 状态 */
    private Integer status;
}
