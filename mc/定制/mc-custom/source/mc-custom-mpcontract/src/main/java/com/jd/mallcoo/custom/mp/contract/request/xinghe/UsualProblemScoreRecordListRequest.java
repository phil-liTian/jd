package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-28
 */
public class UsualProblemScoreRecordListRequest extends BasePageRequest {
    @JsonProperty("Id")
    private int id;

    /**
     * 评论类型
     * 1：已解决
     * 2：未解决
     */
    @JsonProperty(value = "CommentType")
    private int commentType;

    public int getCommentType() {
        return commentType;
    }

    public void setCommentType(int commentType) {
        this.commentType = commentType;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }
}
