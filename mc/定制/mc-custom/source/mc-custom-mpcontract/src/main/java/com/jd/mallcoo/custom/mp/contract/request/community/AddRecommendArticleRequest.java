package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
public class AddRecommendArticleRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    private long articleId;
    /**
     * 推荐类型
     */
    @JsonProperty(value = "RecommendedType")
    private int recommendedType;
    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    private long channelId;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public int getRecommendedType() {
        return recommendedType;
    }

    public void setRecommendedType(int recommendedType) {
        this.recommendedType = recommendedType;
    }

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
