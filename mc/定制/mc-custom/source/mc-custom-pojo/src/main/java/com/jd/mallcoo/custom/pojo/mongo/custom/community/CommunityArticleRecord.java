package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 文章相关动作（点赞，收藏）记录
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityArticleRecord")
public class CommunityArticleRecord extends BaseIDEntity {
    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;
    /**
     * 发文章人的ID
     */
    @Field(value = "ArticleUserId")
    private long ArticleUserId;
    /**
     * 1.点赞
     * 2.收藏
     * 3.转发
     * 4.阅读
     */
    @Field(value = "Type")
    private int type;
    //region 操作人信息
    /**i
     * 用户ID
     */
    @Field(value = "UserId")
    private  long userId;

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
    //endregion
    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     * 标签ID
     */
    @Field(value = "TagId")
    private  long tagId;

    //region  频道&话题
    /**
     * 频道Id
     */
    @Field(value = "ChannelId")
    private long channelId;

    /**
     * 话题ID集合
     */
    @Field(value = "TopicIds")
    private List<Long> topicIds;
    //endregion

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public List<Long> getTopicIds() {
        return topicIds;
    }

    public void setTopicIds(List<Long> topicIds) {
        this.topicIds = topicIds;
    }

    public long getArticleUserId() {
        return ArticleUserId;
    }

    public void setArticleUserId(long articleUserId) {
        ArticleUserId = articleUserId;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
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
}
