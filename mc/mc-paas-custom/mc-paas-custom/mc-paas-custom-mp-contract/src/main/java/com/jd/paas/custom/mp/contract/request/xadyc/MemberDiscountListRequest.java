package com.jd.paas.custom.mp.contract.request.xadyc;


public class MemberDiscountListRequest extends BasePageRequest {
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
