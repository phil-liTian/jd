package com.jd.mallcoo.custom.mpcore.client.article.dto;

/**
 * 内容二级分类列表请求
 */
public class ArticleSubCategoryRequest {
    /**
     * 商场ID
     */
    public Long MallID;
    /**
     * 仅返回未隐藏的（true 只返回未隐藏）
     */
    public Boolean OnlyNotHide;
}