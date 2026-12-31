package com.jd.mallcoo.custom.contract.response.tgl.vic;

import io.swagger.annotations.ApiModelProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约桌台响应
 */
public class VicReservationTableResult {

    @ApiModelProperty(value = "桌台ID")
    private String tableId;

    @ApiModelProperty(value = "桌台名称")
    private String tableName;

    @ApiModelProperty(value = "可容纳人数")
    private Integer capacity;

    @ApiModelProperty(value = "桌台状态（0: 未预约, 1: 已预约）")
    private Integer reservationStatus;

    @ApiModelProperty(value = "桌台位置")
    private String location;

    @ApiModelProperty(value = "桌台图片URL")
    private String imageUrl;

    @ApiModelProperty(value = "桌台描述")
    private String description;

    @ApiModelProperty(value = "是否可用")
    private Boolean enabled;

    @ApiModelProperty(value = "排序序号")
    private Integer sortOrder;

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

    public Integer getReservationStatus() {
        return reservationStatus;
    }

    public void setReservationStatus(Integer reservationStatus) {
        this.reservationStatus = reservationStatus;
    }

    public String getLocation() {
        return location;
    }

    public void setLocation(String location) {
        this.location = location;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Boolean getEnabled() {
        return enabled;
    }

    public void setEnabled(Boolean enabled) {
        this.enabled = enabled;
    }

    public Integer getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(Integer sortOrder) {
        this.sortOrder = sortOrder;
    }
}