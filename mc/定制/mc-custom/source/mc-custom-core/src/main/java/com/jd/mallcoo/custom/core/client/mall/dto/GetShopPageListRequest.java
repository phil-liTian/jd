package com.jd.mallcoo.custom.core.client.mall.dto;

/**
 * 分页获取商户列表请求
 */
public class GetShopPageListRequest {

    public int PageIndex = 1;

    public int PageSize = 10;

    public long MallID;

    public Integer FloorID;

    public Integer BlockID;

    public Integer CommercialTypeID;

    public String Keyword;
}