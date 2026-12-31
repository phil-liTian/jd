package com.jd.mallcoo.custom.core.client.mall.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/4/28 15:39
 * @Desc 商场分类模型V2
 */
public class MallCategoryV2Model {
    /**
     * 父级业态ID(code)
     */
    private int parentID;

    /**
     * 父级业态名称
     */
    private String parentName;

    /**
     * 业态ID(code)
     */
    private int id;

    /**
     * 业态名称
     */
    private String name;

    /**
     * 图标
     */
    private String icon;

    /**
     * 排序
     */
    private int order;

    /**
     * 业态类型，默认:0或者null，餐饮:1
     */
    private Integer categoryType;

    public int getParentID() {
        return parentID;
    }

    public void setParentID(int parentID) {
        this.parentID = parentID;
    }

    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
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

    public int getOrder() {
        return order;
    }

    public void setOrder(int order) {
        this.order = order;
    }

    public Integer getCategoryType() {
        return categoryType;
    }

    public void setCategoryType(Integer categoryType) {
        this.categoryType = categoryType;
    }
}
