package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateCommentStatusRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "CommentId")
    @ApiModelProperty(name = "CommentId",value = "塘Id")
    private long commentId;
    /**
     * 操作类型
     * 1：置顶，
     * 2：删除
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "操作类型（1：置顶；2：取消置顶）")
    private Integer type;

    public long getCommentId() {
        return commentId;
    }

    public void setCommentId(long commentId) {
        this.commentId = commentId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}

