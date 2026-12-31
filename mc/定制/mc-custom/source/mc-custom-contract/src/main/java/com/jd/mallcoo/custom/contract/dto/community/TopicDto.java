package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-06
 */
public class TopicDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(name = "Name",value = "标签名称")
    private  String name;
    /**
     * 状态
     * 0：停用
     * 1：正常
     * 2：推荐
     */
    @JsonProperty(value = "Status")
    @ApiModelProperty(name = "Status",value = "状态（0：停用；1：正常；2：推荐）")
    private int status;
    /**
     * 文章数量
     */
    @JsonProperty(value = "ArticleCount")
    @ApiModelProperty(name = "ArticleCount",value = "文章数量")
    private long articleCount;

    public long getArticleCount() {
        return articleCount;
    }

    public void setArticleCount(long articleCount) {
        this.articleCount = articleCount;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
