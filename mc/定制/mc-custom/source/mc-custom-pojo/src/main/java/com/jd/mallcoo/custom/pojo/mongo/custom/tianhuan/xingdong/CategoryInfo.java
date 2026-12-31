package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.mongodb.core.mapping.Field;

public class CategoryInfo {
    /**
     * id
     */
    @Field("Id")
    private long id;
    /**
     * 名称
     */
    @Field("Name")
    private String name;
    /**
     * 排序
     */
    @Field("Sort")
    private int sort;

    /**
     * 展示名称
     */
    @Field("DisplayName")
    private String displayName;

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
