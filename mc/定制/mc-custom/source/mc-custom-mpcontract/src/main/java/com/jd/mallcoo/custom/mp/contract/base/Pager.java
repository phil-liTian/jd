package com.jd.mallcoo.custom.mp.contract.base;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2021-11-28
 */
public class Pager<T> extends com.jd.mallcoo.contract.Pager<T> {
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
    public Pager(long pageIndex, long pageSize, long totalCount, List<T> data) {
        super(pageIndex,pageSize,totalCount,data);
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

