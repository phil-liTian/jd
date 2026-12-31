package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 核销商家
 */
public class JoinShop {

    @Schema(description = "商场ID（商家对应的商场ID）")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "商家ID")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "商家名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "商家Logo")
    @JsonProperty("Logo")
    private String logo;

    @Schema(description = "补差比例（例：75%在此处值为 75.0）")
    @JsonProperty("CompenScale")
    private double compenScale;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public double getCompenScale() {
        return compenScale;
    }

    public void setCompenScale(double compenScale) {
        this.compenScale = compenScale;
    }
}