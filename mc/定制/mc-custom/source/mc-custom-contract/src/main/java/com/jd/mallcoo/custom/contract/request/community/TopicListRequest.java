package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-06
 */
public class TopicListRequest extends BasePageRequest {
    /**
     * 话题名称（模糊查询）
     */
    @JsonProperty("Name")
    @ApiModelProperty(name = "Name",value = "话题名称（模糊查询）")

    private String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
