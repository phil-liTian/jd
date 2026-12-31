package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class StoreConsumesResponse {

    @ApiModelProperty(value = "储值卡消费明细")
    private List<StoreConsumesModel> items;

    public List<StoreConsumesModel> getItems() {
        return items;
    }

    public void setItems(List<StoreConsumesModel> items) {
        this.items = items;
    }
}
