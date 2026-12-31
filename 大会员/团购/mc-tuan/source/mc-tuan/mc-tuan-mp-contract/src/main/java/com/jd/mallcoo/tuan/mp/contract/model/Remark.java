package com.jd.mallcoo.tuan.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "备注信息DTO")
public class Remark {

    @Schema(description = "文本内容")
    @JsonProperty("Text")
    private String text;

    @Schema(description = "排序")
    @JsonProperty("Order")
    private int order;

    @Schema(description = "颜色")
    @JsonProperty("Color")
    private String color;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public int getOrder() {
        return order;
    }

    public void setOrder(int order) {
        this.order = order;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }
}