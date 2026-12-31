package com.jd.mallcoo.invoicecenter.api.core.client.mall.dto;

/**
 */
public class GetRegionListByNameRequest {

    public String Name;

    public int Depth;

    public GetRegionListByNameRequest(String name, int depth){
         this.Name = name;
         this.Depth = depth;
    }
}
