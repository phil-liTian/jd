package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

public class SaveTSShopIdsRequest extends BaseMallIDRequest {
    private List<Long> shopids;

    public List<Long> getShopids() {
        return shopids;
    }

    public void setShopids(List<Long> shopids) {
        this.shopids = shopids;
    }
}
