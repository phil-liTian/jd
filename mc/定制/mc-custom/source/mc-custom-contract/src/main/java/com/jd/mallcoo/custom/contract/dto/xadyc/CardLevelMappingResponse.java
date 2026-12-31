package com.jd.mallcoo.custom.contract.dto.xadyc;

import io.swagger.annotations.ApiModelProperty;

public class CardLevelMappingResponse {

    @ApiModelProperty(value = "线下卡等级")
    private  String VipGrade;

    @ApiModelProperty(value = "线上卡等级")
    private  Integer CardLevel;

    @ApiModelProperty(value = "猫酷卡等级ID")
    private Integer CardTypeID;

    public String getVipGrade() {
        return VipGrade;
    }

    public void setVipGrade(String vipGrade) {
        VipGrade = vipGrade;
    }

    public Integer getCardLevel() {
        return CardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        CardLevel = cardLevel;
    }

    public Integer getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        CardTypeID = cardTypeID;
    }
}
