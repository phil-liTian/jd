package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
public class RecommendArticlePageRequest extends BasePageRequest {
    /**
     * 标题
     */
    @JsonProperty(value = "ArticleTitle")
    private String articleTitle;
    /**
     * 推荐类型
     */
    @JsonProperty(value = "RecommendedType")
    private Integer recommendedType;
    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    private Long channelId;

    public Integer getRecommendedType() {
        return recommendedType;
    }

    public void setRecommendedType(Integer recommendedType) {
        this.recommendedType = recommendedType;
    }

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public String getArticleTitle() {
        return articleTitle;
    }

    public void setArticleTitle(String articleTitle) {
        this.articleTitle = articleTitle;
    }
}
