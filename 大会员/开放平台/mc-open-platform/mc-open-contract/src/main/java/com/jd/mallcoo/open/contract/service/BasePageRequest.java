package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.Max;
import javax.validation.constraints.Min;

/**
 * @author mallcoo
 */
public class BasePageRequest {
    /**
     * 分页页数
     */
    @Min(value = 1, message = "分页格式不正确")
    private Integer pageIndex = 1;

    /**
     * 分页条数
     */
    @Max(value = 1000, message = "分页格式不正确")
    private Integer pageSize = 10;

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}
