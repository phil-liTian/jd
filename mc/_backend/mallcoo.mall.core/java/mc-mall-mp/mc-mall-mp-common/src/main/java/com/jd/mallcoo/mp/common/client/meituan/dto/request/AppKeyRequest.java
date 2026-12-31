package com.jd.mallcoo.mp.common.client.meituan.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * AppKey请求
 * 对应 C#: AppKeyRequest
 */
@Data
@Accessors(chain = true)
public class AppKeyRequest {
    
    /** 商场ID */
    private Long mallID;
}