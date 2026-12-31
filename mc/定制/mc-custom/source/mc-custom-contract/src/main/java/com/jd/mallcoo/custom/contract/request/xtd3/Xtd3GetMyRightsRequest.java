package com.jd.mallcoo.custom.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3GetMyRightsRequest extends BaseUserIdRequest {

    @JsonProperty("CardLevelID")
    @ApiModelProperty(value = "卡级编码，可选（用户切换卡级时传；不传默认当前用户卡级）")
    private String cardLevelID;

    @JsonProperty("IsFeatured")
    @ApiModelProperty(value = "是否精选：true只查精选权益 不传查全部")
    private Boolean isFeatured;

    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
}
