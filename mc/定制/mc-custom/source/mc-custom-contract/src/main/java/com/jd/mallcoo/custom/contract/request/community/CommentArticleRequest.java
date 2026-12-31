package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-20
 */
public class CommentArticleRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "塘Id")
    private long articleId;

    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    @ApiModelProperty(name = "Content",value = "内容")
    private String content;

    /**
     * 评论Id
     */
    @JsonProperty(value = "CommentId")
    @ApiModelProperty(name = "CommentId",value = "评论Id(评论评论的时候必传，不传默认评论文章)")
    private  Long commentId;

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public Long getCommentId() {
        return commentId;
    }

    public void setCommentId(Long commentId) {
        this.commentId = commentId;
    }
}
