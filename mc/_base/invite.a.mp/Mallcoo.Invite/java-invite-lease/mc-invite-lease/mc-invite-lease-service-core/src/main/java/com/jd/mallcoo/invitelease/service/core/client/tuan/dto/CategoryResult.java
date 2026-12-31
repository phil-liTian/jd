package com.jd.mallcoo.invitelease.service.core.client.tuan.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-25
 */
public class CategoryResult {
    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 姓名
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 权重
     */
    @JsonProperty("Weight")
    private Integer weight;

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

    public Integer getWeight() {
        return weight;
    }

    public void setWeight(Integer weight) {
        this.weight = weight;
    }
}
