package com.jd.mallcoo.crm.contract.response.dto;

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
    private List<E> list;

    public Page() {
    }

    public Page(int pageIndex, int pageSize, long totalCount, List<E> list) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.totalCount = totalCount;
        this.list = list == null ? new ArrayList<>() : list;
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

    public List<E> getList() {
        return list;
    }

    public void setList(List<E> list) {
        this.list = list == null ? new ArrayList<>() : list;
    }
}
