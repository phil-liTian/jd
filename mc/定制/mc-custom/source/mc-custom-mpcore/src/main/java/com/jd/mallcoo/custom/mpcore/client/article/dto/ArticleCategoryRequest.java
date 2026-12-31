package com.jd.mallcoo.custom.mpcore.client.article.dto;

/**
 * 文章分类列表请求
 */
public class ArticleCategoryRequest {
    /**
     * 商场ID
     */
    public Long MallID;

    /**
     * 父级ID（默认 0，查询指定父分类下的子分类）
     */
    public Long ParentID = 0L;

    /**
     * 排序字段（_id[默认]）
     */
    public String sf;

    /**
     * 排序方式 desc(倒序)[默认] asc(正序)
     */
    public String sd;
}