package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-07
 */
public class TopicInfoDto {
    /**
     * 话题id
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 话题名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Id",value = "名称")
    private String name;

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
