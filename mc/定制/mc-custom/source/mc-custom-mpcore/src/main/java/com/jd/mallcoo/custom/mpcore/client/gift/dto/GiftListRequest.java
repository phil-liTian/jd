package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-06
 */
public class GiftListRequest {
    
    @JsonProperty("GiftID")
    private Long giftId;

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 礼品名称（模糊查询）
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 礼品分类（多个分类）
     */
    @JsonProperty("CategoryIDs")
    private List<Long> categoryIDs;
    /**
     * 当前页码
     */
    @JsonProperty("PageIndex")
    private int pageIndex;
    /**
     * 一页显示的数量
     */
    @JsonProperty("PageSize")
    private int pageSize;

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
        this.giftId = giftId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Long> getCategoryIDs() {
        return categoryIDs;
    }

    public void setCategoryIDs(List<Long> categoryIDs) {
        this.categoryIDs = categoryIDs;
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
