package com.jd.paas.custom.service.core.client.mall.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-08-26
 */
public class GetRegionListBySubsetIDRequest {
    /**
     * 区域ID
     */
    public long ID;

    public GetRegionListBySubsetIDRequest(long id){
         this.ID = id;
    }
}
