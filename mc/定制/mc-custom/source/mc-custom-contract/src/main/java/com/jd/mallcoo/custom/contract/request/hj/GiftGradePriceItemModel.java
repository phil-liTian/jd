package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

public class GiftGradePriceItemModel {

    @ApiModelProperty(value = "会员等级ID", name = "CardTypeID")
    @JsonProperty("CardTypeID")
    private Long cardTypeID;

    @ApiModelProperty(value = "会员等级名称", name = "CardTitle")
    @JsonProperty("CardTitle")
    private String cardTitle;

    @ApiModelProperty(value = "所需积分数（原价）", name = "OriginalPoints")
    @JsonProperty("OriginalPoints")
    private Long originalPoints;

    @ApiModelProperty(value = "所需积分数（现价）", name = "CurrentPoints")
    @JsonProperty("CurrentPoints")
    private Long currentPoints;

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getOriginalPoints() { return originalPoints; }
    public void setOriginalPoints(Long originalPoints) { this.originalPoints = originalPoints; }
    public Long getCurrentPoints() { return currentPoints; }
    public void setCurrentPoints(Long currentPoints) { this.currentPoints = currentPoints; }
}
