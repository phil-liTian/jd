package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 图文发布结果模型
 * 对应 C#: ArticlePublishResultModel
 */
@Data
@Accessors(chain = true)
public class ArticlePublishResultModel {
    
    /** 图文消息ID */
    private Long articleId;
    
    /** 媒体ID */
    private String mediaId;
    
    /** 发布状态 */
    private Integer status;
    
    /** 发布时间 */
    private String publishTime;
}
