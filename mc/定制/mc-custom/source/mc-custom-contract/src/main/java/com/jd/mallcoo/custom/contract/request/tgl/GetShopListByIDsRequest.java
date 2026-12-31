package com.jd.mallcoo.custom.contract.request.tgl;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.util.List;

public class GetShopListByIDsRequest extends BaseMallIDRequest {
    //
    // 摘要:
    //     商户ID集合
    private List<Long> shopIds;

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
