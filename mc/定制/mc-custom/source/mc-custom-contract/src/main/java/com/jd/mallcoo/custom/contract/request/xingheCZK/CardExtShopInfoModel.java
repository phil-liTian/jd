package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ShopInfoV2Dto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class CardExtShopInfoModel extends CardExtInfoModel{

    @ApiModelProperty(value = "卡账目")
    private BigDecimal cardBalanceDecimal;

    public BigDecimal getCardBalanceDecimal() {
        return cardBalanceDecimal;
    }

    public void setCardBalanceDecimal(BigDecimal cardBalanceDecimal) {
        this.cardBalanceDecimal = cardBalanceDecimal;
    }

    @ApiModelProperty(value = "支持商户")
    private List<ShopInfoV2Dto> shopInfoList;

    public List<ShopInfoV2Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

}
