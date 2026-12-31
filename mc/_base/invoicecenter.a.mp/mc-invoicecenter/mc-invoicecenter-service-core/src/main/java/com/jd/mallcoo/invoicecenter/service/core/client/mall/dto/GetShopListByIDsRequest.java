package com.jd.mallcoo.invoicecenter.service.core.client.mall.dto;

import java.util.List;

public class GetShopListByIDsRequest {
    //
    // 摘要:
    //     商户ID集合
    public List<Long> shopIds;

    //
    // 摘要:
    //     项目ID
    public long MallID;

    public GetShopListByIDsRequest(){}

    public GetShopListByIDsRequest(long mallID, List<Long> shops){
        this.MallID = mallID;
        this.shopIds = shops;
    }

}
