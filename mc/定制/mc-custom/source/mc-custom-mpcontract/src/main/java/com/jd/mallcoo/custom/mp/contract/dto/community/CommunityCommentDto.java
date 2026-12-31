package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class CommunityCommentDto extends BaseEntityDto {
    //region 评论人信息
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
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;
    //endregion
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    private String  content;
    /**
     * 文章ID
     */
    @JsonProperty(value = "ArticleId")
    private long articleId;
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleNo")
    private String articleNo;
    /**
     * 评论ID
     */
    @JsonProperty(value = "CommentId")
    private  Long commentId;
    /**
     * 点赞数
     */
    @JsonProperty(value = "LikeCount")
    private long likeCount;
    //region 被评论人信息
    /**
     * 被评论人用户ID
     */
    @JsonProperty(value = "BeCommentUserId")
    private long beCommentUserId;
    /**
     * 头像
     */
    @JsonProperty("BeCommentAvatar")
    private String beCommentAvatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "BeCommentNickName")
    private String beCommentNickName;
    /**
     * 手机号
     */
    @JsonProperty(value = "BeCommentMobile")
    private String beCommentMobile;
    //endregion
    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 日志
     */
    @JsonProperty(value = "Logs")
    private List<OperateLogDto> logs;

    /**
     * 最后一次人工日志
     */
    @JsonProperty(value = "manualLog")
    private OperateLogDto manualLog;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public String getArticleNo() {
        return articleNo;
    }

    public void setArticleNo(String articleNo) {
        this.articleNo = articleNo;
    }

    public Long getCommentId() {
        return commentId;
    }

    public void setCommentId(Long commentId) {
        this.commentId = commentId;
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

    public String getBeCommentMobile() {
        return beCommentMobile;
    }

    public void setBeCommentMobile(String beCommentMobile) {
        this.beCommentMobile = beCommentMobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }

    public OperateLogDto getManualLog() {
        return manualLog;
    }

    public void setManualLog(OperateLogDto manualLog) {
        this.manualLog = manualLog;
    }
}
