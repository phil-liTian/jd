package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取模板请求
 * 对应 C#: GetTemplateRequest
 */
@Data
@Accessors(chain = true)
public class GetTemplateRequest {
    
    /** 模板ID */
    private String templateId;
    
    /** 商场ID */
    private Long mallId;
}
