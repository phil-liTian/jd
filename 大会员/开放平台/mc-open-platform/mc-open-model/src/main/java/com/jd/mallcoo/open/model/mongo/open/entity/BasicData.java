package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author fanweihua3
 */
@Document(collection = "BasicData")
public class BasicData extends EntityBase {

    /**
     * 编号
     */
    @Field("Code")
    private String code;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 父节点ID
     */
    @Field("ParentID")
    private Long parentId;

    /**
     * 排序编号
     */
    @Field("SortNum")
    private Long sortNum;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Long getSortNum() {
        return sortNum;
    }

    public void setSortNum(Long sortNum) {
        this.sortNum = sortNum;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}

