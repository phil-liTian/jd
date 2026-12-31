package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class Xtd3SaveCardLevelBgRequest extends BaseMallIDRequest {

    @JsonProperty("List")
    @ApiModelProperty(value = "卡级背景图列表")
    private List<CardLevelBgItem> list;

    public static class CardLevelBgItem {
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("BackgroundImage")
        @ApiModelProperty(value = "卡级背景图")
        private String backgroundImage;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getBackgroundImage() { return backgroundImage; }
        public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
    }

    public List<CardLevelBgItem> getList() { return list; }
    public void setList(List<CardLevelBgItem> list) { this.list = list; }
}
