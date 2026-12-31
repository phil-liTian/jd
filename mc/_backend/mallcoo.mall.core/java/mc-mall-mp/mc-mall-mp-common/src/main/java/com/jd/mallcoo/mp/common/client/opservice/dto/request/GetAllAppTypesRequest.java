package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取所有应用类型请求
 * 对应 C#: GetAllAppTypesRequest
 */
@Data
@Accessors(chain = true)
public class GetAllAppTypesRequest {
    
    /** 商场ID */
    private Long mallID;
}
