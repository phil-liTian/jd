package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-21
 */
public class UpdateArticleStatusRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "塘Id")
    private long articleId;
    /**
     * 操作类型
     * 1：置顶，
     * 2：删除
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "操作类型（1：置顶，2：删除）")
    private Integer type;

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
