package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2025/8/28
 */
public class UpdateStockCountRequest extends BaseIdRequest {

    /**
     * 库存
     * 正数加，
     * 负数减
     */
    @JsonProperty("StockCount")
    private  long  stockCount;

    public long getStockCount() {
        return stockCount;
    }

    public void setStockCount(long stockCount) {
        this.stockCount = stockCount;
    }
}
