package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class ArticleRequest extends BaseMallIDRequest {
    /**
     * 帖子Id
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "帖子Id")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
