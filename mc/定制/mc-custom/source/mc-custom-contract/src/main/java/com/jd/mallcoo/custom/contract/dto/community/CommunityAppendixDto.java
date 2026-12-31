package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class CommunityAppendixDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(name = "UserId",value = "用户ID")
    private  long userId;
    /**
     * 1:文本
     * 2:图片
     * 3:视频
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（2:图片；3:视频）")
    private int type;
    /**
     * 内容
     * 文本的时候是内容
     * 图片的时候是图片链接
     * 视频的时候是视频链接
     */
    @JsonProperty(value = "Content")
    @ApiModelProperty(name = "Content",value = "图片的时候是图片链接/视频的时候是视频链接")
    private String content;
    /**
     * 文章ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "文章ID")
    private long articleId;

    /**
     * 塘ID
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘ID")
    private long circleId;
    /**
     *标签ID
     */
    @JsonProperty(value = "TagId")
    @ApiModelProperty(name = "TagId",value = "标签ID")
    private long tagId;

    /**
     * 评论时间
     */
    @JsonProperty("ArticleTime")
    @ApiModelProperty(name = "ArticleTime",value = "帖子发布时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime articleTime;

    public LocalDateTime getArticleTime() {
        return articleTime;
    }

    public void setArticleTime(LocalDateTime articleTime) {
        this.articleTime = articleTime;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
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
}
