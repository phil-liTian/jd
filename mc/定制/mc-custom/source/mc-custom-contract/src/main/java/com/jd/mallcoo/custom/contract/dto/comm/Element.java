package com.jd.mallcoo.custom.contract.dto.comm;


import java.util.HashMap;
import java.util.List;

public class Element {
    /**
     * 元素名称
     */
    private String name;
    /**
     * 元素权重
     */
    private Integer weight;
    /**
     * 元素包含的属性
     */
    private HashMap<String, MetaData> property;
    /**
     * 元素的扩展数据
     */
    private List<String> expand;
    /**
     * 链接配置
     */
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