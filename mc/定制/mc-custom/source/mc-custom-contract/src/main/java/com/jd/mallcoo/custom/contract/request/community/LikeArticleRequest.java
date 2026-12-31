package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class LikeArticleRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "塘Id")
    private long articleId;
    /**
     * 类型
     * 1：点赞
     * 2：取消点赞
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：点赞；2：取消点赞）")
    private int type;

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
