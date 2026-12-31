package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class TSShopIdResponse  extends BaseDto {

    private List<Long> shopIds;

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
