package com.jd.mallcoo.custom.mp.contract.request.zhonghuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;


public class ZhongHuanShopRecommendedDishesShopRequest extends BaseMallIDRequest {

    private long shopId;
    public long getShopId() { return shopId; }
    public void setShopId(long shopId) { this.shopId = shopId; }
}
