package com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 取消授权请求
 * 对应 C#: CancelAuthRequest
 */
@Data
@Accessors(chain = true)
public class CancelAuthRequest {
    
    /** ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
}