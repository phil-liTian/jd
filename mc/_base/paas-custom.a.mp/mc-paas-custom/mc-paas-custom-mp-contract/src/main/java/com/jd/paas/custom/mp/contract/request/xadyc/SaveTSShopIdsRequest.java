package com.jd.paas.custom.mp.contract.request.xadyc;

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
