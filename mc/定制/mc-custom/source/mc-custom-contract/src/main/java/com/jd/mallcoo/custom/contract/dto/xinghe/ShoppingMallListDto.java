package com.jd.mallcoo.custom.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
public class ShoppingMallListDto {
    /**
     * 榜单ID
     */
    @ApiModelProperty(value = "榜单ID",name = "Id")
    @JsonProperty(value = "Id")
    private long id;

    /**
     * 榜单名称
     */
    @ApiModelProperty(value = "榜单名称",name = "Name")
    @JsonProperty(value = "Name")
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
