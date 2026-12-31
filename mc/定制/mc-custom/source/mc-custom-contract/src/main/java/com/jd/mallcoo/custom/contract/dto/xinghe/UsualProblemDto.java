package com.jd.mallcoo.custom.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
public class UsualProblemDto {

    @JsonProperty(value = "Id")
    private long id;
    /**
     * 问题
     */
    @JsonProperty(value = "Question")
    private String question;

    /**
     * 答案
     */
    @JsonProperty(value = "Answer")
    private String answer;

    /**
     * 关键字
     */
    @JsonProperty(value = "Keywords")
    private List<String> keywords;
    /**
     * 评论类型
     * 1：已解决
     * 2：未解决
     */
    @ApiModelProperty(value = "评论类型(1：已解决;2：未解决)" ,name = "CommentType")
    @JsonProperty(value = "CommentType")
    private Integer commentType;

    public Integer getCommentType() {
        return commentType;
    }

    public void setCommentType(Integer commentType) {
        this.commentType = commentType;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getQuestion() {
        return question;
    }

    public void setQuestion(String question) {
        this.question = question;
    }

    public String getAnswer() {
        return answer;
    }

    public void setAnswer(String answer) {
        this.answer = answer;
    }

    public List<String> getKeywords() {
        return keywords;
    }

    public void setKeywords(List<String> keywords) {
        this.keywords = keywords;
    }
}
