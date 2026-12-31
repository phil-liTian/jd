package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 移除微信分享应用缓存请求
 * 对应 C#: RemoveWeixinShareAppCacheRequest
 */
@Data
@Accessors(chain = true)
public class RemoveWeixinShareAppCacheRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 应用ID */
    private String appID;
}
