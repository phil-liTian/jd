package com.jd.mallcoo.custom.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
public class UsualProblemListRequest extends BaseMallIDRequest {
    /**
     * 问题
     */
    @JsonProperty(value = "Question")
    private String question;
    /**
     * 获取条数
     */
    @JsonProperty(value = "PageSize")
    private int pageSize;

    public int getPageSize() {
        return pageSize==0?3:pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public String getQuestion() {
        return question;
    }

    public void setQuestion(String question) {
        this.question = question;
    }
}
