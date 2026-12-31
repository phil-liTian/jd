package com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:46
 * @desc : 文件描述
 */
public class GetMallListRequest {
    public GetMallListRequest(List<Long> mids,Integer pageIndex,Integer pageSize)
    {
        this.MallIDList = mids;
        this.PageIndex = pageIndex;
        this.PageSize = pageSize;
    }

    public GetMallListRequest(boolean status,int pageSize)
    {
        this.Status = status?1:0;
        this.PageIndex = 1;
        this.PageSize = pageSize;
    }

    public List<Long> MallIDList;

    public Integer PageIndex;

    public Integer PageSize;

    public Integer Status;
}
