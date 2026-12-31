package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新应用配置状态请求
 * 对应 C#: UpdateAppConfigStatusRequest
 */
@Data
@Accessors(chain = true)
public class UpdateAppConfigStatusRequest {
    
    /** 平台 */
    private String platForm;
    
    /** 商场ID */
    private Long mallID;
    
    /** ID */
    private Long id;
    
    /** 应用ID */
    private String appId;
    
    /** 配置ID */
    private Long configID;
    
    /** 状态 */
    private Integer status;
    
    /** 更新人 */
    private String updator;
    
    /** 更新人ID */
    private Long updatorID;
}
