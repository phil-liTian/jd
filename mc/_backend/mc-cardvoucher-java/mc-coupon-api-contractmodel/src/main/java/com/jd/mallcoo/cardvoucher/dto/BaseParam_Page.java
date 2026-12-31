package com.jd.mallcoo.cardvoucher.dto;

import java.io.Serializable;

/**
 * 基础分页参数
 */
public class BaseParam_Page extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 每页显示数据的数量
     */
    private int PageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    private long MinID;

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 默认构造函数
     */
    public BaseParam_Page() {
        MinID = 0;
        PageSize = 10;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long minID) {
        MinID = minID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}