package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class StoreSaleResponse {

    @ApiModelProperty(value = "卡列表")
    private List<StoreCardModel> items;

    public List<StoreCardModel> getItems() {
        return items;
    }

    public void setItems(List<StoreCardModel> items) {
        this.items = items;
    }

    public static class StoreCardModel{

        @ApiModelProperty(value = "猫酷方卡唯一编号")
        private String cardorderno;//	string		猫酷方卡唯一编号
        @ApiModelProperty(value = "活动储值卡号")
        private String storecardno;//	string		活动储值卡号

        public String getCardorderno() {
            return cardorderno;
        }

        public void setCardorderno(String cardorderno) {
            this.cardorderno = cardorderno;
        }

        public String getStorecardno() {
            return storecardno;
        }

        public void setStorecardno(String storecardno) {
            this.storecardno = storecardno;
        }
    }

}
