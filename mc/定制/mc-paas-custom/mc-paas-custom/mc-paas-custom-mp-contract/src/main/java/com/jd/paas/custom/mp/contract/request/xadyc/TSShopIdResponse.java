package com.jd.paas.custom.mp.contract.request.xadyc;


import com.jd.paas.custom.mp.contract.base.BaseDTO;

import java.util.List;

public class TSShopIdResponse  extends BaseDTO {

    private List<Long> shopIds;

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
