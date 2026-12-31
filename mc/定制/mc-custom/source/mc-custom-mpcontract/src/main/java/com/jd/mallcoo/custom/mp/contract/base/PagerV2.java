package com.jd.mallcoo.custom.mp.contract.base;

import com.jd.mallcoo.custom.mp.contract.response.wuyue.SelectedMallInfoRes;

import java.util.List;

/**
 * ygm
 */
public class PagerV2<T> {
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
     * 已勾选商场
     */
    private List<SelectedMallInfoRes> mallData;

    public PagerV2(long pageIndex, long pageSize, long totalCount, List<T> data, List<SelectedMallInfoRes> mallData) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.totalCount = totalCount;
        this.data = data;
        this.mallData = mallData;
    }

    public List<SelectedMallInfoRes> getMallData() {
        return mallData;
    }

    public void setMallData(List<SelectedMallInfoRes> mallData) {
        this.mallData = mallData;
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

