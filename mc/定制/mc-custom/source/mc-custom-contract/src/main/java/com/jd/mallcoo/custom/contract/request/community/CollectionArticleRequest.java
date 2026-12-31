package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class CollectionArticleRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "塘Id")
    private long articleId;
    /**
     * 类型
     * 1：收藏
     * 2：取消收藏
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：收藏；2：取消收藏）")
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
