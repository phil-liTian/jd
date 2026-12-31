package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取小程序授权列表请求
 * 对应 C#: GetMiniAppAuthListRequest
 */
@Data
@Accessors(chain = true)
public class GetMiniAppAuthListRequest {
    
    /** 商场ID */
    private Long mallID;
}
