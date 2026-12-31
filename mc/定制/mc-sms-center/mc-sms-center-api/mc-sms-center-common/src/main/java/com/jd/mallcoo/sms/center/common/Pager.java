package com.jd.mallcoo.sms.center.common;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author mallcoo
 */
public class Pager<T> {
    /**
     * 页索引
     */
    @JsonProperty(value = "PageIndex")
    private long pageIndex;

    /**
     * 页大小
     */
    @JsonProperty(value = "PageSize")
    private long pageSize;

    /**
     * 数据总行数
     */
    @JsonProperty(value = "TotalCount")
    private long totalCount;

    /**
     * 数据结果
     */
    @JsonProperty(value = "Data")
    private List<T> data;

    public Pager(long pageIndex, long pageSize, long totalCount, List<T> data) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.totalCount = totalCount;
        this.data = data;
    }

    public long getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(long pageIndex) {
        this.pageIndex = pageIndex;
    }

    public long getPageSize() {
        return pageSize;
    }

    public void setPageSize(long pageSize) {
        this.pageSize = pageSize;
    }

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }

    public List<T> getData() {
        return data;
    }

    public void setData(List<T> data) {
        this.data = data;
    }
}
