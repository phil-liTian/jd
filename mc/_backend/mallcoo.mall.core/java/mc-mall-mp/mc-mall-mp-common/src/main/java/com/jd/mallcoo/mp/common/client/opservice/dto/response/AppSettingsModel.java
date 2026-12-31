package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 应用设置模型
 * 对应 C#: AppSettingsModel
 */
@Data
@Accessors(chain = true)
public class AppSettingsModel {
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用类型 */
    private Integer appType;
    
    /** 设置值 */
    private String settings;
    
    /** 创建时间 */
    private String createTime;
    
    /** 更新时间 */
    private String updateTime;
}
