package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
@Document(collection = "CommunityRecommendArticle")
public class CommunityRecommendArticle  extends BaseMallIdEntity  {
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 帖子ID
     */
    @Field(value = "ArticleId")
    private long articleId;
    /**
     * 标题
     */
    @Field(value = "ArticleTitle")
    private String articleTitle;
    /**
     * 帖子ID
     */
    @Field(value = "ArticleNo")
    private String articleNo;
    /**
     * 推荐类型
     * 1:推荐
     * 2:频道
     */
    @Field(value = "RecommendedType")
    private int recommendedType;
    /**
     * 频道id
     */
    @Field(value = "ChannelId")
    private long channelId;
    /**
     * 频道名称
     */
    @Field(value = "ChannelName")
    private String channelName;

    /**
     * 权重
     */
    @Field(value = "Rank")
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
