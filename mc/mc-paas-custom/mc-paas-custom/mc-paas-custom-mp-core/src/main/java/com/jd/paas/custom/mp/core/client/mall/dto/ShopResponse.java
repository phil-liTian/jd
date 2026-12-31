package com.jd.paas.custom.mp.core.client.mall.dto;

import java.util.List;

public class ShopResponse {
    private List<ShopType> data2;
    private List<Shop> data;

    public List<ShopType> getData2() {
        return data2;
    }

    public void setData2(List<ShopType> data2) {
        this.data2 = data2;
    }

    public List<Shop> getData() {
        return data;
    }

    public void setData(List<Shop> data) {
        this.data = data;
    }

    public ShopResponse() {
    }

    public ShopResponse(List<ShopType> data2, List<Shop> data) {
        this.data2 = data2;
        this.data = data;
    }
}
