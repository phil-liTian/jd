package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 适用商场
 */
public class JoinMall {

    @Schema(description = "商场ID")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "商场名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "商场Logo")
    @JsonProperty("Logo")
    private String logo;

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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }
}