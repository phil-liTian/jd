package com.jd.mallcoo.custom.contract.request.zhonghuan;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class ZhongHuanShopRecommendedDishesRequest extends BaseMallIDRequest {

    private long shopId;
    public long getShopId() { return shopId; }
    public void setShopId(long shopId) { this.shopId = shopId; }
}
