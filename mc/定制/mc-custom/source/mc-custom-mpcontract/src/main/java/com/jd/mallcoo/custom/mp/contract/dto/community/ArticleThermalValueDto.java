package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ArticleThermalValueDto {
    /**
     * 帖子的评论数
     */
    @JsonProperty(value = "CommentCount")
    private long commentCount;
    /**
     * 帖子的点赞量
     */
    @JsonProperty(value = "LikeCount")
    private long likeCount;

    /**
     *  帖子的阅读量
     */
    @JsonProperty(value = "ReadCount")
    private long readCount;
    /**
     *  帖子的收藏量
     */
    @JsonProperty(value = "CollectionCount")
    private int collectionCount;
    /**
     * 分享数量
     */
    @JsonProperty(value = "ShareCount")
    private long shareCount;

    public long getReadCount() {
        return readCount;
    }

    public void setReadCount(long readCount) {
        this.readCount = readCount;
    }

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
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

    public int getCollectionCount() {
        return collectionCount;
    }

    public void setCollectionCount(int collectionCount) {
        this.collectionCount = collectionCount;
    }
}
