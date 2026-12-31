package com.jd.mallcoo.custom.pojo.mongo.common;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class MetaData {

    @Field(value = "Name")
    private String name;
    @Field(value = "En_Name")
    private String en_name;
    @Field(value = "Type")
    private Integer type;
    @Field(value = "Value")
    private String value;
    @Field(value = "Explain")
    private String explain;
    /**
     * 是否需要权限
     */
    @Field(value = "HasPermission")
    private Boolean hasPermission;

    public Boolean getHasPermission() {
        if (hasPermission == null) {
            return false;
        }
        return hasPermission;
    }

    public void setHasPermission(Boolean hasPermission) {
        this.hasPermission = hasPermission;
    }

    public String getEn_name() {
        return en_name;
    }

    public void setEn_name(String en_name) {
        this.en_name = en_name;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }
}
