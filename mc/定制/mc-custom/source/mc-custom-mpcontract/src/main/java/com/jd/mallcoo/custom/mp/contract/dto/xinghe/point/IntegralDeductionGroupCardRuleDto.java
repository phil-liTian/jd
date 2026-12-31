package com.jd.mallcoo.custom.mp.contract.dto.xinghe.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class IntegralDeductionGroupCardRuleDto {
    /// <summary>
    /// 卡等级
    /// </summary>
    @ApiModelProperty(value = "卡等级")
    private long cardID;

    /// <summary>
    /// 卡名称
    /// </summary>
    @ApiModelProperty(value = "卡名称")
    @JsonProperty("CardTitle")
    private String cardTitle;

    @ApiModelProperty(value = "卡等级")
    @JsonProperty("CardLevel")
    private Integer cardLevel;

    /// <summary>
    /// 抵现比例
    /// </summary>
    @ApiModelProperty(value = "抵现比例")
    private double cashInRatio;

    public long getCardID() {
        return cardID;
    }

    public void setCardID(long cardID) {
        this.cardID = cardID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public double getCashInRatio() {
        return cashInRatio;
    }

    public void setCashInRatio(double cashInRatio) {
        this.cashInRatio = cashInRatio;
    }
}
