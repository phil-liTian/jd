package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-05
 */
public class PromotionListRequest {
    
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 不在列表中展示【1、展示所有数据;其他展示列中数据】
     */
    @JsonProperty("ShowInListType")
    private Integer showInListType ;

    /**
     * 1:活动
     * 2：优惠
     * 活动用途
     */
    @JsonProperty("UsedForType")
    private Integer usedForType ;
    /**
     * 分类id
     */
    @JsonProperty("CategoryID")
    private Long categoryID ;
    /**
     * 二级分类
     */
    @JsonProperty("SubCategoryID")
    private Long subCategoryID ;

    /**
     * 1|进行中，2|即将开始，3|已结束
     */
    @JsonProperty("State")
    private Integer state ;

    /**
     * 展示状态：1|是展示状态且在展示时间内
     */
    @JsonProperty("ShowState")
    private Integer showState ;

    private int sortField ;


    private int pageIndex ;


    private int pageSize ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getShowInListType() {
        return showInListType;
    }

    public void setShowInListType(Integer showInListType) {
        this.showInListType = showInListType;
    }

    public Integer getUsedForType() {
        return usedForType;
    }

    public void setUsedForType(Integer usedForType) {
        this.usedForType = usedForType;
    }

    public Long getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Long categoryID) {
        this.categoryID = categoryID;
    }

    public Long getSubCategoryID() {
        return subCategoryID;
    }

    public void setSubCategoryID(Long subCategoryID) {
        this.subCategoryID = subCategoryID;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public Integer getShowState() {
        return showState;
    }

    public void setShowState(Integer showState) {
        this.showState = showState;
    }

    public int getSortField() {
        return sortField;
    }

    public void setSortField(int sortField) {
        this.sortField = sortField;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }
}
