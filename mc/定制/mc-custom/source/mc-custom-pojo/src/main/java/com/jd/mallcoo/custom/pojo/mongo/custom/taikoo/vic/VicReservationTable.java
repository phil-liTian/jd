package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * 预约桌台信息表
 * 用于存储可预约的桌台基本信息
 */
@Document(collection = "VicReservationTable")
public class VicReservationTable extends BaseIDEntity {

    /**
     * 桌台ID
     */
    private String tableId;

    /**
     * 桌台名称
     */
    private String tableName;

    /**
     * 桌号分类
     */
    private String cateName;

    /**
     * 桌台编码
     */
    private String tableNum;

    /**
     * 可容纳人数
     */
    private Integer capacity;

    /**
     * 桌台描述
     */
    private String description;

    /**
     * 是否可用
     * false: 不可用
     * true: 可用
     */
    private boolean enabled = true;

    /**
     * 排序序号
     */
    private int sortOrder = 0;

    public String getTableId() {
        return tableId;
    }

    public void setTableId(String tableId) {
        this.tableId = tableId;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public Integer getCapacity() {
        return capacity;
    }

    public void setCapacity(Integer capacity) {
        this.capacity = capacity;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public boolean getEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public int getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(int sortOrder) {
        this.sortOrder = sortOrder;
    }

    public String getTableNum() {
        return tableNum;
    }

    public void setTableNum(String tableNum) {
        this.tableNum = tableNum;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public String getCateName() {
        return cateName;
    }

    public void setCateName(String cateName) {
        this.cateName = cateName;
    }
}