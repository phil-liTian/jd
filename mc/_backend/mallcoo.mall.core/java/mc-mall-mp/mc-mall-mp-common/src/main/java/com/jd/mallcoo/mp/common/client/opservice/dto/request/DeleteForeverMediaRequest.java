package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 删除永久素材请求
 * 对应 C#: DeleteForeverMediaRequest
 */
@Data
@Accessors(chain = true)
public class DeleteForeverMediaRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 媒体ID */
    private String mediaId;
    
    /** 素材类型 */
    private String type;
}
