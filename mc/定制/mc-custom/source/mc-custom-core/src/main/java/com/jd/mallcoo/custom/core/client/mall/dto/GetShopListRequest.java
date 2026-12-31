package com.jd.mallcoo.custom.core.client.mall.dto;

/**
 * 获取商户列表请求
 */
public class GetShopListRequest {

    /**
     * 商场ID
     */
    public long MallID;

    /**
     * 楼层ID
     */
    public Integer FloorID;

    /**
     * 按关键字搜索
     */
    public String Keyword;

    /**
     * true时获取商户优惠信息
     */
    public boolean IsGetPromtion;

    /**
     * 获取商户个数
     */
    public int Count;

    /**
     * 街区ID
     */
    public Integer BlockID;
}