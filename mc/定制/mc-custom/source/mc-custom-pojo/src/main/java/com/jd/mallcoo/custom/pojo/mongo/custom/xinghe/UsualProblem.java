package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 *星河常见问题
 */
@Document(collection = "XingHeUsualProblem")
public class UsualProblem extends BaseMallIdEntity {

    /**
     * 问题
     */
    @Field(value = "Question")
    private String question;

    /**
     * 答案
     */
    @Field(value = "Answer")
    private String answer;

    /**
     * 关键字
     */
    @Field(value = "Keywords")
    private List<String> keywords;

    /**
     * 状态
     * 1：展示
     * 2：隐藏
     */
    @Field(value = "Status")
    private int status;

    /**
     * 已解决的数量
     */
    @Field(value = "ResolvedCount")
    private long resolvedCount;

    /**
     * 未解决的数量
     */
    @Field(value = "UnresolvedCount")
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

    public List<String> getKeywords() {
        return keywords;
    }

    public void setKeywords(List<String> keywords) {
        this.keywords = keywords;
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
}
