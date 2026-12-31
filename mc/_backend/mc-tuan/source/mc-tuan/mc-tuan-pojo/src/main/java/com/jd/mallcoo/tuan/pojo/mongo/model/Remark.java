package com.jd.mallcoo.tuan.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 备注信息类
 */
public class Remark {
    /**
     * 文本内容
     */
    @Field("Text")
    private String text;

    /**
     * 排序
     */
    @Field("Order")
    private int order;

    /**
     * 颜色
     */
    @Field("Color")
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