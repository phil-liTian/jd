package com.jd.mallcoo.contract;

public class PageModel implements IValidate {

    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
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
        if (pageIndex <= 0) {
            return "页索引，从1开始";
        }
        if (pageSize < 1) {
            return "每页数量，最小为1";
        }
        return null;
    }

}