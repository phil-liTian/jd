package com.jd.mallcoo.custom.mp.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-28
 */
public class UsualProblemScoreRecordDto  {
    /**
     * 问题ID
     */
    @JsonProperty(value = "ProblemId")
    private long problemId;

    /**
     * 用户Id
     */
    @JsonProperty(value = "UserId")
    private long userId;

    /**
     * 卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 评论类型
     * 1：已解决
     * 2：未解决
     */
    @JsonProperty(value = "CommentType")
    private int commentType;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    private LocalDateTime updateTime;

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getProblemId() {
        return problemId;
    }

    public void setProblemId(long problemId) {
        this.problemId = problemId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public int getCommentType() {
        return commentType;
    }

    public void setCommentType(int commentType) {
        this.commentType = commentType;
    }
}
