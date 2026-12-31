package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityCommentRecord")
public class CommunityCommentRecord extends BaseIDEntity {
    /**
     * 评论ID
     */
    @Field(value = "CommentId")
    private  long commentId;
    /**
     * 1.点赞
     */
    @Field(value = "Type")
    private int type;
    /**i
     * 用户ID
     */
    @Field(value = "UserId")
    private  long userId;
    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;

    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     *标签ID
     */
    @Field(value = "TagId")
    private long tagId;
    /**
     * 被点赞人id
     * 只有点赞子集评论才存在
     */
    @Field(value = "BeCommentUserId")
    private Long beCommentUserId;

    public long getCommentId() {
        return commentId;
    }

    public void setCommentId(long commentId) {
        this.commentId = commentId;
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

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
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

    public Long getBeCommentUserId() {
        return beCommentUserId;
    }

    public void setBeCommentUserId(Long beCommentUserId) {
        this.beCommentUserId = beCommentUserId;
    }
}
