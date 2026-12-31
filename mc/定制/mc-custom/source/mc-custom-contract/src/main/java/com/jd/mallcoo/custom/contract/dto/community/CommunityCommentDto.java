package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-09-20
 */
public class CommunityCommentDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    //region 评论人信息
    /**
     * 评论人UserId
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(name = "UserId",value = "评论人UserId")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @ApiModelProperty(name = "Avatar",value = "头像")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    @ApiModelProperty(name = "NickName",value = "昵称")
    private String nickName;
    //endregion
    /**
     * 文章ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "帖子ID")
    private long articleId;
    /**
     * 帖子编号
     */
    @JsonProperty(value = "ArticleNo")
    @ApiModelProperty(name = "ArticleNo",value = "帖子编号")
    private String articleNo;
    /**
     * 被评论的评论ID
     */
    @JsonProperty(value = "CommentId")
    @ApiModelProperty(name = "CommentId",value = "被评论的评论ID，有值表示评论评论且被评论相关字段才有值")
    private  Long commentId;
    /**
     * 点赞数
     */
    @JsonProperty(value = "LikeCount")
    @ApiModelProperty(name = "LikeCount",value = "点赞的数量")
    private long likeCount;
    //region 被评论人信息
    /**
     * 被评论人用户ID
     */
    @JsonProperty(value = "BeCommentUserId")
    @ApiModelProperty(name = "BeCommentUserId",value = "被评论人用户ID")
    private long beCommentUserId;
    /**
     * 头像
     */
    @JsonProperty("BeCommentAvatar")
    @ApiModelProperty(name = "BeCommentAvatar",value = "被评论人头像")
    private String beCommentAvatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "BeCommentNickName")
    @ApiModelProperty(name = "BeCommentNickName",value = "被评论人昵称")
    private String beCommentNickName;
    //endregion

    //region 判断
    /**
     * 当前用户是否点赞
     */
    @JsonProperty(value = "hasLike")
    @ApiModelProperty(name = "hasLike",value = "当前用户是否点赞")
    private boolean hasLike;
    //endregion

    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    @ApiModelProperty(name = "Content",value = "内容")
    private String  content;

    /**
     * 评论时间
     */
    @JsonProperty("CreateTime")
    @ApiModelProperty(name = "CreateTime",value = "评论时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 状态
     * 0：删除
     * 1:正常
     * 2:置顶
     */
    @ApiModelProperty(name = "Status",value = "评论时间")
    @JsonProperty(value ="Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getCommentId() {
        return commentId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public boolean isHasLike() {
        return hasLike;
    }

    public void setHasLike(boolean hasLike) {
        this.hasLike = hasLike;
    }

    public void setCommentId(Long commentId) {
        this.commentId = commentId;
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

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
    }

    public long getLikeCount() {
        return likeCount;
    }

    public void setLikeCount(long likeCount) {
        this.likeCount = likeCount;
    }

    public long getBeCommentUserId() {
        return beCommentUserId;
    }

    public void setBeCommentUserId(long beCommentUserId) {
        this.beCommentUserId = beCommentUserId;
    }

    public String getBeCommentAvatar() {
        return beCommentAvatar;
    }

    public void setBeCommentAvatar(String beCommentAvatar) {
        this.beCommentAvatar = beCommentAvatar;
    }

    public String getBeCommentNickName() {
        return beCommentNickName;
    }

    public void setBeCommentNickName(String beCommentNickName) {
        this.beCommentNickName = beCommentNickName;
    }
}
