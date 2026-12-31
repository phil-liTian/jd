package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
public class UpdateUsualProblemRequest extends BaseMallIDRequest {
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
