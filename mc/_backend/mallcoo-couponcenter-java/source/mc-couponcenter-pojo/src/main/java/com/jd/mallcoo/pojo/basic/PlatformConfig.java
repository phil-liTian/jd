package com.jd.mallcoo.pojo.basic;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 券模块支持能力配置
 */
@Document(collection = "PlatformConfig")
public class PlatformConfig {

    /**
     * 自动增长列
     */
    @Id
    private String id;

    /**
     * 券平台类别
     * 注：原C#中为PlatformType枚举类型
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 标准类型
     * 注：原C#中为StandardType枚举类型
     */
    @Field("StandardType")
    private int standardType;

    /**
     * 支持的商场ID集合【仅定制平台有值】
     */
    @Field("MallIDList")
    private List<Long> mallIDList;

    /**
     * 支持的能力集合
     * 注：原C#中为List<SupportAbility>类型，SupportAbility为枚举类型
     */
    @Field("IncludeSupportList")
    private List<Integer> includeSupportList;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public int getStandardType() {
        return standardType;
    }

    public void setStandardType(int standardType) {
        this.standardType = standardType;
    }

    public List<Long> getMallIDList() {
        return this.mallIDList;
    }

    public void setMallIDList(List<Long> mallIDList) {
        this.mallIDList = mallIDList;
    }

    public List<Integer> getIncludeSupportList() {
        return includeSupportList;
    }

    public void setIncludeSupportList(List<Integer> includeSupportList) {
        this.includeSupportList = includeSupportList;
    }
}
