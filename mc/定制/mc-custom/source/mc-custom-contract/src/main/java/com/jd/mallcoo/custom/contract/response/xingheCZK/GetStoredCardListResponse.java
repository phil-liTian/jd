package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetStoredCardListResponse {

    @ApiModelProperty(value = "提货卡列表")
    List<GetShoppingCardModel> cocoList;

    @ApiModelProperty(value = "品类提货卡列表")
    List<GetShoppingCardModel> shoppingCardList;

    public List<GetShoppingCardModel> getCocoList() {
        return cocoList;
    }

    public void setCocoList(List<GetShoppingCardModel> cocoList) {
        this.cocoList = cocoList;
    }

    public List<GetShoppingCardModel> getShoppingCardList() {
        return shoppingCardList;
    }

    public void setShoppingCardList(List<GetShoppingCardModel> shoppingCardList) {
        this.shoppingCardList = shoppingCardList;
    }
}
