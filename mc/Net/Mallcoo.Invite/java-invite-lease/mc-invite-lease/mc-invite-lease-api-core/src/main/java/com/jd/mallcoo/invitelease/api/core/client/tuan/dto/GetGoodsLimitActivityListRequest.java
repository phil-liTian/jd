package com.jd.mallcoo.invitelease.api.core.client.tuan.dto;

/**
 * 获取团购限时活动列表请求
 * 对应 C# GetGoodsLimitActivityListRequest
 * @author mallcoo
 */
public class GetGoodsLimitActivityListRequest {
    /**
     * 商场ID
     */
    public Long MallID;

    /**
     * 活动名称（可选）
     */
    public String Name;

    /**
     * 页码（默认1）
     */
    public Integer PageIndex;

    /**
     * 页大小（默认10）
     */
    public Integer PageSize;

    /**
     * 是否分页
     */
    public Boolean Paging;

    public GetGoodsLimitActivityListRequest() {
        this.PageIndex = 1;
        this.PageSize = 10;
        this.Paging = true;
    }
}