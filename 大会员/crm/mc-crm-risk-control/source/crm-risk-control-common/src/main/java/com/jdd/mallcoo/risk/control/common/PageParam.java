package com.jdd.mallcoo.risk.control.common;

import com.fasterxml.jackson.annotation.JsonIgnore;

import javax.validation.constraints.Max;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 分页参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public class PageParam {
    /**
     * 上一次所在页的最后一条数据id
     */
    private Long lastId;

    /**
     * 上一次的页索引
     */
    private int prePageIndex;

    /**
     * 页索引
     */
    @Min(1)
    private int pageIndex;

    /**
     * 每页数量
     */
    //@Max(2000)
    private int pageSize;

    /**
     * 忽略的行数
     */
    @JsonIgnore
    private long skipCount;

    public PageParam() {
    }

    public PageParam(int pageIndex, int pageSize) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
    }

    public Long getLastId() {
        return lastId;
    }

    public void setLastId(Long lastId) {
        this.lastId = lastId;
    }

    public int getPrePageIndex() {
        return prePageIndex;
    }

    public void setPrePageIndex(int prePageIndex) {
        this.prePageIndex = prePageIndex;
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

    public long getSkipCount() {
        if (this.lastId != null) {
            return Math.abs(pageIndex - prePageIndex - 1) * pageSize;
        }
        else{
            return (pageIndex - 1) * pageSize;
        }
    }
}
