package com.jd.mallcoo.mp.common.client.custom.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场扩展配置请求
 * 对应 C#: MallExtentionConfigRequest
 */
@Data
@Accessors(chain = true)
public class GetMallExtentionConfigRequest {
    
    /** 商场ID */
    private Long mallID;
}