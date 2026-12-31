package com.jd.mallcoo.custom.contract.base;

import io.swagger.annotations.ApiModelProperty;

public class PageModel implements ICustomValidate {
    @ApiModelProperty(value = "页索引，从1开始", required = true)
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @ApiModelProperty(value = "每页数量，最小为1", required = true)
    private int pageSize;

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

    @Override
    public String validate() {
        if (pageIndex < 1) {
            return "页索引，从1开始";
        }
        if (pageSize < 1) {
            return "每页数量，最小为1";
        }
        return null;
    }

}
