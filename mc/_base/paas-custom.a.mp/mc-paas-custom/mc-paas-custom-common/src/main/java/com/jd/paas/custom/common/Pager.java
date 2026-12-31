package com.jd.paas.custom.common;

import java.util.List;

/**
 * @author mallcoo
 */
public class Pager<T> {
    /**
     * 页索引
     */
    private long pageIndex;

    /**
     * 页大小
     */
    private long pageSize;

    /**
     * 数据总行数
     */
    private long totalCount;

    /**
     * 数据结果
     */
    private List<T> data;

    /**
     * 默认构造函数，用于JSON反序列化
     */
    public Pager() {
    }

    public Pager(long totalCount, List<T> data) {
        this.totalCount = totalCount;
        this.data = data;
    }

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
