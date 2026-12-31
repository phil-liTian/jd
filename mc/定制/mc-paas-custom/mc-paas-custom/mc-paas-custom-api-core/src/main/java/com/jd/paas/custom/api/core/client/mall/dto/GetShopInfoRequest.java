package com.jd.paas.custom.api.core.client.mall.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-08-26
 */
public class GetShopInfoRequest {
    /**
     * 项目ID
     */
    public long MallID;
    /**
     * 商户ID
     */
    public Long ShopID ;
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

    public GetShopInfoRequest(){
    }
    public GetShopInfoRequest(long mallID,long shopID){
         this.MallID=mallID;
         this.ShopID=shopID;
    }
}
