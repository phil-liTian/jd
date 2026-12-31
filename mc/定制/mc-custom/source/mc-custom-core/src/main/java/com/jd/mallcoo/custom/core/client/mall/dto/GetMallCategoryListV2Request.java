package com.jd.mallcoo.custom.core.client.mall.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/4/28 15:36
 * @Desc TODO
 */
public class GetMallCategoryListV2Request {
    /**
     * MallID
     */
    private long mallID;

    /**
     * 页数，默认为1
     */
    private int pageIndex = 1;

    /**
     * 分页大小，不填默认20
     */
    private int pageSize = 20;
    
    /**
     * 无参构造函数
     */
    public GetMallCategoryListV2Request() {
    }
    
    /**
     * 全参构造函数
     * 
     * @param mallID 商场ID
     * @param pageIndex 页数
     * @param pageSize 分页大小
     */
    public GetMallCategoryListV2Request(long mallID, int pageIndex, int pageSize) {
        this.mallID = mallID;
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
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
}
