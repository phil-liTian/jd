package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.util.ArrayList;
import java.util.List;

/**
 * 分页数据封装
 *
 * @author GYH
 * @date 2020-10-16
 */
public class Page<E> {
    /**
     * 页索引
     */
    private int pageIndex;

    /**
     * 页大小
     */
    private int pageSize;

    /**
     * 查询总数量
     */
    private long totalCount;

    /**
     * 数据列表
     */
    private List<E> data;

    public Page() {
    }

    public Page(int pageIndex, int pageSize, long totalCount, List<E> list) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.totalCount = totalCount;
        this.data = list == null ? new ArrayList<>() : list;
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

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }

    public List<E> getData() {
        return data;
    }

    public void setData(List<E> data) {
        this.data = data == null ? new ArrayList<>() : data;
    }
}
