package com.jd.mallcoo.custom.contract.dto.ljsg;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.dto.taikoo.PartnerConfig;
import com.jd.mallcoo.custom.contract.dto.taikoo.TaikooTagConfigModel;
import com.jd.mallcoo.custom.contract.dto.xadyc.CardLevelMappingResponse;
import io.swagger.annotations.ApiModelProperty;

import java.util.HashMap;
import java.util.List;

public class LJSGExpressCardConfigModel {

    @ApiModelProperty(value = "业主卡ID")
    @JsonProperty("CardTypeID")
    private Integer cardTypeID;

    @JsonProperty("CardLevel")
    private Integer cardLevel;

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }
}
