package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 创建并发布图文请求
 * 对应 C#: CreateDraftAndPublishArticleRequest
 */
@Data
@Accessors(chain = true)
public class CreateDraftAndPublishArticleRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 标题 */
    private String title;
    
    /** 内容 */
    private String content;
    
    /** 封面图片URL */
    private String thumbUrl;
    
    /** 作者 */
    private String author;
    
    /** 摘要 */
    private String digest;
    
    /** 原文链接 */
    private String contentSourceUrl;
    
    /** 是否显示封面 */
    private Boolean showCoverPic;
    
    /** 图文素材列表 */
    private List<ArticleItem> articles;
    
    /**
     * 图文素材项
     */
    @Data
    @Accessors(chain = true)
    public static class ArticleItem {
        private String title;
        private String content;
        private String thumbMediaId;
        private String author;
        private String digest;
        private String contentSourceUrl;
        private Integer showCoverPic;
    }
}
