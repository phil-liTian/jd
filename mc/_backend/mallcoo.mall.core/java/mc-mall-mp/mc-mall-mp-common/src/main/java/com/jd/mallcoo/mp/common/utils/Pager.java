package com.jd.mallcoo.mp.common.utils;

import java.util.List;

/**
 * 分页工具类
 * 代理 com.jd.mallcoo.mp.common.Pager
 */
public class Pager<T> {
    private com.jd.mallcoo.mp.common.Pager<T> delegate;

    public Pager(){}

    public Pager(long pageIndex, long pageSize, long totalCount, List<T> data) {
        this.delegate = new com.jd.mallcoo.mp.common.Pager<>(pageIndex, pageSize, totalCount, data);
    }

    public long getPageIndex() {
        return delegate.getPageIndex();
    }

    public void setPageIndex(long pageIndex) {
        delegate.setPageIndex(pageIndex);
    }

    public long getPageSize() {
        return delegate.getPageSize();
    }

    public void setPageSize(long pageSize) {
        delegate.setPageSize(pageSize);
    }

    public long getTotalCount() {
        return delegate.getTotalCount();
    }

    public void setTotalCount(long totalCount) {
        delegate.setTotalCount(totalCount);
    }

    public List<T> getData() {
        return delegate.getData();
    }

    public void setData(List<T> data) {
        delegate.setData(data);
    }
}
