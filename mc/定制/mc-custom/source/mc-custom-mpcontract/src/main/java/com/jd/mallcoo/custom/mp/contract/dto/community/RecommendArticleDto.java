package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
public class RecommendArticleDto extends BaseEntityDto {
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    private String nickName;
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    private long articleId;
    /**
     * 标题
     */
    @JsonProperty(value = "ArticleTitle")
    private String articleTitle;
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleNo")
    private String articleNo;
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
     * 频道名称
     */
    @JsonProperty(value = "ChannelName")
    private String channelName;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public String getArticleTitle() {
        return articleTitle;
    }

    public void setArticleTitle(String articleTitle) {
        this.articleTitle = articleTitle;
    }

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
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

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }
}
