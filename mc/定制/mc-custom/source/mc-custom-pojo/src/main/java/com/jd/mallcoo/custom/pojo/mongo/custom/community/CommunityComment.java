package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
public class CommunityComment extends BaseIDEntity {
    //region 评论人信息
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
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    //endregion
    /**
     * 内容
     */
    @Field(value = "Content")
    private String  content;
    /**
     * 文章ID
     */
    @Field(value = "ArticleId")
    private long articleId;
    /**
     * 帖子ID
     */
    @Field(value = "ArticleNo")
    private String articleNo;
    /**
     * 评论ID
     */
    @Field(value = "CommentId")
    private  Long commentId;
    /**
     * 点赞数
     */
    @Field(value = "LikeCount")
    private long likeCount;
    //region 被评论人信息
    /**
     * 被评论人用户ID
     */
    @Field(value = "BeCommentUserId")
    private long beCommentUserId;
    /**
     * 头像
     */
    @Field("BeCommentAvatar")
    private String beCommentAvatar;
    /**
     * 昵称
     */
    @Field(value = "BeCommentNickName")
    private String beCommentNickName;
    /**
     * 手机号
     */
    @Field(value = "BeCommentMobile")
    private String beCommentMobile;
    //endregion
    /**
     * 状态
     * 0：删除
     * 1:正常
     * 2:置顶
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    /**
     * 最后一次人工日志
     */
    @Field(value = "manualLog")
    private OperateLog manualLog;
    /**
     * 更新用户信息
     */
    @Field(value = "UpdateUserInfoTime")
    private LocalDateTime updateUserInfoTime;

    public LocalDateTime getUpdateUserInfoTime() {
        return updateUserInfoTime;
    }

    public void setUpdateUserInfoTime(LocalDateTime updateUserInfoTime) {
        this.updateUserInfoTime = updateUserInfoTime;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public OperateLog getManualLog() {
        return manualLog;
    }

    public void setManualLog(OperateLog manualLog) {
        this.manualLog = manualLog;
    }
}
