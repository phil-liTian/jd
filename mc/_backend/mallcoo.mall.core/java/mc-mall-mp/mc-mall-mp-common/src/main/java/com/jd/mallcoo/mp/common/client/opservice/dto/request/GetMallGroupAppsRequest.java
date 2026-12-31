package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场组应用列表请求
 * 对应 C#: GetMallGroupAppsRequest
 */
@Data
@Accessors(chain = true)
public class GetMallGroupAppsRequest {
    
    /** 商场组ID */
    private Long mallGroupID;
}
