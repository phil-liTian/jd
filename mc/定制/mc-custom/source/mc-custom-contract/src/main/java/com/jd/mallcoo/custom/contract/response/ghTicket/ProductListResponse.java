package com.jd.mallcoo.custom.contract.response.ghTicket;

import java.util.List;

public class ProductListResponse {

    private int pageNum; //当前页码
    private int pageSize;//每页记录数
    private int total;//总记录数
    private int pages;//总页数
    private List<ProductInfoResponse> list;

    public List<ProductInfoResponse> getList() {
        return list;
    }

    public void setList(List<ProductInfoResponse> list) {
        this.list = list;
    }

    public int getPageNum() {
        return pageNum;
    }

    public void setPageNum(int pageNum) {
        this.pageNum = pageNum;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public int getTotal() {
        return total;
    }

    public void setTotal(int total) {
        this.total = total;
    }

    public int getPages() {
        return pages;
    }

    public void setPages(int pages) {
        this.pages = pages;
    }
}
