package com.jd.paas.custom.mp.core.client.mall.dto;

public class GetShopInfoRequest {
    /**
     * 商场ID
      */
    public long MallID;
    /**
     * 商户ID
      */
    public long ShopID ;
    /**
     * 商家编号
      */
    public String ShopCode ;
    /**
     *  商家主数据ID
      */
    public String MainID ;
    /**
     * 是否忽略状态
      */
    public boolean IsIgoredStatus ;

    /**
     * 下架状态(0:未下架，1:下架,2:全部)
     */
    public Integer ShelfOff;

    /**
     * 搜索关键字
     */
    public String Keyword;
}
