package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-07-07
 */
public class PromotionListWithTotalRequest {
    /**
     * 所在商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 活动用途
     * 1:活动
     * 2：优惠
     */
    @JsonProperty("UsedForType")
    private Integer usedForType;

    /**
     * 状态
     * -1:删除
     * 0：禁用
     * 1：启动
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 活动ID
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 自定义分类ID(一级)
     */
    @JsonProperty("CategoryID")
    private Long categoryId;

    /**
     * 自定义分类ID(二级)
     */
    @JsonProperty("SubCategoryID")
    private Long subCategoryId;

    /**
     * 不在活动列表中展示（true不展示，false才展示）
     */
    @JsonProperty("NotShowInList")
    private Boolean notShowInList;

    /**
     * 0|即将开始，1|进行中，2|已结束
     */
    @JsonProperty("Plane")
    private Integer plane;

    /**
     * 关键字
     */
    @JsonProperty("keyword")
    private String keyword;


    /**
     * 排序字段 (_id[默认])
     */
    @JsonProperty("sf")
    private String sf;


    /**
     * 排序方式 desc(倒序)[默认] asc(正序)
     */
    @JsonProperty("sd")
    private String sd;


    /**
     * 页数
     */
    @JsonProperty("PageIndex")
    private int PageIndex;


    /**
     * 数量
     */
    @JsonProperty("PageSize")
    private int PageSize;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getUsedForType() {
        return usedForType;
    }

    public void setUsedForType(Integer usedForType) {
        this.usedForType = usedForType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public Boolean getNotShowInList() {
        return notShowInList;
    }

    public void setNotShowInList(Boolean notShowInList) {
        this.notShowInList = notShowInList;
    }

    public Integer getPlane() {
        return plane;
    }

    public void setPlane(Integer plane) {
        this.plane = plane;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public String getSf() {
        return sf;
    }

    public void setSf(String sf) {
        this.sf = sf;
    }

    public String getSd() {
        return sd;
    }

    public void setSd(String sd) {
        this.sd = sd;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int pageIndex) {
        PageIndex = pageIndex;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }
}
