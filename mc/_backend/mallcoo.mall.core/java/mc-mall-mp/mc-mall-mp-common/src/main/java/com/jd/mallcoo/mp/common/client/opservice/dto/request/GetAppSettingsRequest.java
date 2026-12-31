package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取应用设置请求
 * 对应 C#: GetAppSettingsRequest
 */
@Data
@Accessors(chain = true)
public class GetAppSettingsRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用类型 */
    private Integer appType;
}
