package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 设置应用设置请求
 * 对应 C#: SetAppSettingsRequest
 */
@Data
@Accessors(chain = true)
public class SetAppSettingsRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用类型 */
    private Integer appType;
    
    /** 设置值 */
    private String settings;
}
