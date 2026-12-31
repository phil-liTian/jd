package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetProductListRequest {
    /**
     * 商场Id
     */
    public long MallID ;

    /**
     * 商品Id
     */
    public long ShopID;

    public String ProductName;

    public Integer PageIndex;

    public Integer PageSize;


}