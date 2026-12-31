package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
@Document(collection = "XingHeUsualProblemScoreRecord")
public class UsualProblemScoreRecord extends BaseIDEntity {

    /**
     * 问题ID
     */
    @Field(value = "ProblemId")
    private long problemId;

    /**
     * 用户Id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 评论类型
     * 1：已解决
     * 2：未解决
     */
    @Field(value = "CommentType")
    private int commentType;

    public int getCommentType() {
        return commentType;
    }

    public void setCommentType(int commentType) {
        this.commentType = commentType;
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
}
