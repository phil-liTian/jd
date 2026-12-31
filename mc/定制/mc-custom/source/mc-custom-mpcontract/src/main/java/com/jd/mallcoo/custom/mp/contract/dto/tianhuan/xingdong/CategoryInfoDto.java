package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CategoryInfoDto {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 展示名称
     */
    @JsonProperty("DisplayName")
    private String displayName;
    /**
     * 排序
     */
    @JsonProperty("Sort")
    private int sort;

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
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

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }
}
