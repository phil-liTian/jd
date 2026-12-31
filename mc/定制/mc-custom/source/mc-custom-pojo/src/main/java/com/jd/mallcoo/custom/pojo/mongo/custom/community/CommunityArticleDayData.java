package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description 帖子相关天的数据
 */
public class CommunityArticleDayData extends BaseStringEntity {
    @Field("MallID")
    public Long mallId;
    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;
    /**
     * 时间
     */
    @Field(value = "Time")
    private LocalDate Time;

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
    private long collectionCount;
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

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public LocalDate getTime() {
        return Time;
    }

    public void setTime(LocalDate time) {
        Time = time;
    }

    public long getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(long commentCount) {
        this.commentCount = commentCount;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public long getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(long collectionCount) {
        this.collectionCount = collectionCount;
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
}
