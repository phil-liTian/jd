package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetCardTypeByBinNoRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "卡列表")
    private List<StoredCardModel> cardList;

    public List<StoredCardModel> getCardList() {
        return cardList;
    }

    public void setCardList(List<StoredCardModel> cardList) {
        this.cardList = cardList;
    }

    public static class StoredCardModel {

        @ApiModelProperty(value = "级别")
        private String cardLever;

        @ApiModelProperty(value = "卡号")
        private String cardNo;

        public String getCardLever() {
            return cardLever;
        }

        public void setCardLever(String cardLever) {
            this.cardLever = cardLever;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }
    }
}
