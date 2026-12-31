package com.jd.mallcoo.custom.pojo.mongo.common;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.HashMap;
import java.util.List;

/**
 * 元素配置
 */
public class Element implements Serializable {
    /**
     * 元素名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 元素权重
     */
    @Field(value = "Weight")
    private Integer weight;
    /**
     * 元素包含的属性
     */
    @Field(value = "Property")
    private HashMap<String, MetaData> property;
    /**
     * 元素的扩展数据
     */
    @Field(value = "Expand")
    private List<String> expand;

    /**
     * 链接配置
     */
    @Field(value = "LinkConfig")
    private LinkConfig linkConfig;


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

    public HashMap<String, MetaData> getProperty() {
        return property;
    }

    public void setProperty(HashMap<String, MetaData> property) {
        this.property = property;
    }

    public List<String> getExpand() {
        return expand;
    }

    public void setExpand(List<String> expand) {
        this.expand = expand;
    }

    public LinkConfig getLinkConfig() {
        return linkConfig;
    }

    public void setLinkConfig(LinkConfig linkConfig) {
        this.linkConfig = linkConfig;
    }
}
