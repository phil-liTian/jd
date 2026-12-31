package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 业态信息
 */
public class CategoryInfoDto {
    /**
     * id
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "id", name = "Id")
    private long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "名称", name = "Name")
    private String name;

    /**
     * 排序
     */
    @JsonProperty("Sort")
    @ApiModelProperty(value = "排序", name = "Sort")
    private int sort;

    /**
     * 展示名称
     */
    @JsonProperty("DisplayName")
    @ApiModelProperty(value = "展示名称", name = "DisplayName")
    private String displayName;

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

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
    }
}