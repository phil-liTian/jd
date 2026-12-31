package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-13
 */
public class MallCardFieldsCModel {
    /**
     * ID
     */
    @JsonProperty("_id")
    private String id;

    /**
     * 字段英文名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 中文说明
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 排序
     */
    @JsonProperty("Sort")
    private int sort;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }
}
