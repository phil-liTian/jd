package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 删除图文请求
 * 对应 C#: DeleteArticleRequest
 */
@Data
@Accessors(chain = true)
public class DeleteArticleRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 图文消息ID */
    private Long articleId;
    
    /** 媒体ID */
    private String mediaId;
}
