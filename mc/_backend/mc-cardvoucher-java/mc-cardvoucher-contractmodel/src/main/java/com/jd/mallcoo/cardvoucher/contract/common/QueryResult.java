package com.jd.mallcoo.cardvoucher.contract.common;

import java.util.List;

/**
 * 查询结果封装类
 */

public  class QueryResult<T> {
    private final List<T> list;
    private final long count;

    public QueryResult(List<T> list, long count) {
        this.list = list;
        this.count = count;
    }

    public List<T> getList() {
        return list;
    }

    public long getCount() {
        return count;
    }
}
