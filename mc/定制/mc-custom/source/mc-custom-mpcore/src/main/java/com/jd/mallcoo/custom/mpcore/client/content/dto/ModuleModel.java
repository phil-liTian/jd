package com.jd.mallcoo.custom.mpcore.client.content.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 模块信息
 */
public class ModuleModel {

    @JsonProperty("ID")
    private Integer id;

    @JsonProperty("Title")
    private String title;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("Icon")
    private String icon;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }
}