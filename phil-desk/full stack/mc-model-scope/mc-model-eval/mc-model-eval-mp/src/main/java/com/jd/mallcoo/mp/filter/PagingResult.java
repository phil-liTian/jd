package com.jd.mallcoo.mp.filter;

import java.util.List;

/**
 * 分页查询结果。
 */
public class PagingResult<T> {
    public static <T> PagingResult<T> of(List<T> list, PagingSpec paging) {
        var pagingResult = new PagingResult<T>();
        pagingResult.setPaging(paging);
        pagingResult.setList(list);
        return pagingResult;
    }

    private List<T> list;
    private PagingSpec paging;

    public List<T> getList() {
        return list;
    }

    private void setList(List<T> list) {
        this.list = list;
    }

    public PagingSpec getPaging() {
        return paging;
    }

    private void setPaging(PagingSpec paging) {
        this.paging = paging;
    }
}
