package com.jd.mallcoo.custom.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
public class EvaluateAnswerRequest extends BaseMallIDRequest {

    /**
     * id
     */
    @JsonProperty(value = "Id")
    private long id;

    /**
     * 评论类型
     * 1：已解决
     * 2：未解决
     */
    @JsonProperty(value = "CommentType")
    private int commentType;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getCommentType() {
        return commentType;
    }

    public void setCommentType(int commentType) {
        this.commentType = commentType;
    }
}
