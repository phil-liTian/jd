package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-15
 */
@Document(collection = "CommunityUser")
public class CommunityUser extends BaseIDEntity {
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;
    /**
     * 关注的标签
     */
    @Field(value = "TagInfos")
    private List<CommunityTagInfo> tagInfos;
    /**
     *
     塘订阅量
     */
    @Field(value = "SubscriptionCount")
    private long subscriptionCount;
    //region 帖子的累计点赞量，阅读量，评论量，转发量，收藏量，帖子总数
    /**
     * 评论数
     */
    @Field(value = "CommentCount")
    private long commentCount;
    /**
     * 点赞数
     */
    @Field(value = "LikeCount")
    private long likeCount;
    /**
     *收藏量
     */
    @Field(value = "CollectionCount")
    private int collectionCount;
    /**
     * 分享数量
     */
    @Field(value = "ShareCount")
    private long shareCount;
    /**
     * 阅读量
     */
    @Field(value = "ReadCount")
    private long readCount;
    /**
     * 文章数量
     */
    @Field(value = "ArticleCount")
    private long articleCount;
    //endregion
    /**
     *浏览量
     */
    @Field(value = "ViewsCount")
    private long viewsCount;

    public long getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(long commentCount) {
        this.commentCount = commentCount;
    }

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public long getReadCount() {
        return readCount;
    }

    public void setReadCount(long readCount) {
        this.readCount = readCount;
    }

    public long getArticleCount() {
        return articleCount;
    }

    public void setArticleCount(long articleCount) {
        this.articleCount = articleCount;
    }

    public long getViewsCount() {
        return viewsCount;
    }

    public void setViewsCount(long viewsCount) {
        this.viewsCount = viewsCount;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public List<CommunityTagInfo> getTagInfos() {
        return tagInfos;
    }

    public void setTagInfos(List<CommunityTagInfo> tagInfos) {
        this.tagInfos = tagInfos;
    }

    public long getSubscriptionCount() {
        return subscriptionCount;
    }

    public void setSubscriptionCount(long subscriptionCount) {
        this.subscriptionCount = subscriptionCount;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
    }
}
