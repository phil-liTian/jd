package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-20
 */
public class LikeCommentRequest extends BaseMallIDRequest {
    /**
     * 评论ID
     */
    @JsonProperty(value = "CommentId")
    @ApiModelProperty(name = "CommentId",value = "评论ID")
    private long commentId;
    /**
     * 类型
     * 1：点赞
     * 2：取消点赞
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：点赞；2：取消点赞）")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getCommentId() {
        return commentId;
    }

    public void setCommentId(long commentId) {
        this.commentId = commentId;
    }
}
