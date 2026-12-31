package com.jd.mallcoo.custom.mpcore.client.mall.dto;

import javax.print.DocFlavor;

public class GetMallCategoryListV2 {

    /**
     * MallID
     */
    public long MallID ;
    /**
     * 业态级别
     */
    public Integer Level ;
    /**
     * 父级业态ID(code)
     */
    public Integer ParentID;
    /**
     * 页数 ，默认为1
     */
    public int PageIndex ;
    /**
     * 分页大小，不填默认20
     */
    public int PageSize;
}
