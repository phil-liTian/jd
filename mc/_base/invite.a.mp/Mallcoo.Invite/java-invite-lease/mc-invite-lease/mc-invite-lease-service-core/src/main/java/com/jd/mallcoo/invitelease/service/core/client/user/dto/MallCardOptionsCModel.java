package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2025-01-13
 */
public class MallCardOptionsCModel {
    /**
     * 字段英文名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 字段关联数据
     */
    @JsonProperty("OptionsRelations")
    private Map<String, String> optionsRelations;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Map<String, String> getOptionsRelations() {
        return optionsRelations;
    }

    public void setOptionsRelations(Map<String, String> optionsRelations) {
        this.optionsRelations = optionsRelations;
    }
}
