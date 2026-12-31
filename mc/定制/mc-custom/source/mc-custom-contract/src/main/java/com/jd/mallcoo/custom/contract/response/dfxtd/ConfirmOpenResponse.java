package com.jd.mallcoo.custom.contract.response.dfxtd;

import io.swagger.annotations.ApiModelProperty;

public class ConfirmOpenResponse {

    @ApiModelProperty(value = "开通类型：1/升级成功 2/保级成功")
    private Integer type;

    @ApiModelProperty(value = "目标卡级名称")
    private String cardTitleUp;

    @ApiModelProperty(value = "当前卡")
    private String cardTitle;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getCardTitleUp() {
        return cardTitleUp;
    }

    public void setCardTitleUp(String cardTitleUp) {
        this.cardTitleUp = cardTitleUp;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }
}
