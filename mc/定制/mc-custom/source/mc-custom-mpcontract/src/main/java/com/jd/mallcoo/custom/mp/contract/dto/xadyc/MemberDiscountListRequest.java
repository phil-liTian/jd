package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class MemberDiscountListRequest extends BasePageRequestV2 {
    private String storeLocation;

    public String floor;

    private String brands;

    public String getStoreLocation() {
        return storeLocation;
    }

    public void setStoreLocation(String storeLocation) {
        this.storeLocation = storeLocation;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getBrands() {
        return brands;
    }

    public void setBrands(String brands) {
        this.brands = brands;
    }
}
