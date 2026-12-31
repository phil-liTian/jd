package com.jd.mallcoo.custom.mp.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
public class UsualProblemDto {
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
     * 主键
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 状态
     * 1：展示
     * 2：隐藏
     */
    @JsonProperty("Status")
    private  int status;

    /**
     * 已解决的数量
     */
    @JsonProperty(value = "ResolvedCount")
    private long resolvedCount;

    /**
     * 未解决的数量
     */
    @JsonProperty(value = "UnresolvedCount")
    private long unresolvedCount;

    public long getResolvedCount() {
        return resolvedCount;
    }

    public void setResolvedCount(long resolvedCount) {
        this.resolvedCount = resolvedCount;
    }

    public long getUnresolvedCount() {
        return unresolvedCount;
    }

    public void setUnresolvedCount(long unresolvedCount) {
        this.unresolvedCount = unresolvedCount;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
