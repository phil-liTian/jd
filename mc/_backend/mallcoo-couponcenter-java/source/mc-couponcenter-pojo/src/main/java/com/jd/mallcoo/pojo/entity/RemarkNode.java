package com.jd.mallcoo.pojo.entity;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 备用字段
 */
public class RemarkNode {
    /**
     * 原始字段名
     */
    @Field("OriginalName")
    private String originalName;

    /**
     * 原始字段值
     */
    @Field("OriginalValue")
    private String originalValue;

    /**
     * 描述字段名
     */
    @Field("DescName")
    private String descName;

    /**
     * 描述字段值
     */
    @Field("DescValue")
    private String descValue;

    // Getters and Setters

    public String getOriginalName() {
        return originalName;
    }

    public void setOriginalName(String originalName) {
        this.originalName = originalName;
    }

    public String getOriginalValue() {
        return originalValue;
    }

    public void setOriginalValue(String originalValue) {
        this.originalValue = originalValue;
    }

    public String getDescName() {
        return descName;
    }

    public void setDescName(String descName) {
        this.descName = descName;
    }

    public String getDescValue() {
        return descValue;
    }

    public void setDescValue(String descValue) {
        this.descValue = descValue;
    }
}
