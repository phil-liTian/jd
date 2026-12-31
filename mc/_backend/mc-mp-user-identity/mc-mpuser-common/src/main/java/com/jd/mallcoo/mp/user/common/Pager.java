package com.jd.mallcoo.mp.user.common;

import lombok.Data;

import java.util.List;

/**
 * 数据分页包装类
 *
 * @author damon
 * @date 2020-08-13
 */
@Data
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

    public Pager(long pageIndex, long pageSize, long totalCount, List<T> data) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.totalCount = totalCount;
        this.data = data;
    }
}
