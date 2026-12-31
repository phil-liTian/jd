package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @Author penghaiqing3
 * @Date 2024/12/31 15:07
 * @Desc
 */
public class ChangeStockRequest extends BaseIdRequest {
    /**
     * 库存 增加为正数，减少为负数
     */
    private int stock;

    public int getStock() {
        return stock;
    }

    public void setStock(int stock) {
        this.stock = stock;
    }
}
