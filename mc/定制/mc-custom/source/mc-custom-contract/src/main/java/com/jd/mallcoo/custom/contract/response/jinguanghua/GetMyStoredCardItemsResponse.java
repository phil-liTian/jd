package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetMyStoredCardItemsResponse {
    @ApiModelProperty(value = "卡列表")
    private List<GetMyStoredCardResponse> items;

    public List<GetMyStoredCardResponse> getItems() {
        return items;
    }

    public void setItems(List<GetMyStoredCardResponse> items) {
        this.items = items;
    }
}
