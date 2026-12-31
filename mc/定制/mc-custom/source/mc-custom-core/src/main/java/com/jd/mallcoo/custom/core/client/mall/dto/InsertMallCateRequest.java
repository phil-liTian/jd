package com.jd.mallcoo.custom.core.client.mall.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/4/28 16:00
 * @Desc TODO
 */
public class InsertMallCateRequest {
    /**
     * MallID
     */
    private long mallID;

    /**
     * 父业态ID（如果新增的业态是一级业态则不需要填写）
     */
    private Integer parentID;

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

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public Integer getParentID() {
        return parentID;
    }

    public void setParentID(Integer parentID) {
        this.parentID = parentID;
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
