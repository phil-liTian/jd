package com.jd.mallcoo.custom.mpcore.client.medal.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
public class MedalPager<T> {

    private List<T> data;

    private long pageIndex;


    private  long pageSize;

    private  long totalCount;

    public List<T> getData() {
        return data;
    }

    public void setData(List<T> data) {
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
}
