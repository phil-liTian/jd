package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

public class GetMyStoreCardListResponse extends GetMyStoredCardResponse{
    /**
     * 储值卡活动编码
     */
    @ApiModelProperty(value = "储值卡活动编码")
    private String cardActivityNo;

    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    private String cardName;

    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样图片地址")
    private String cardImage;

    /**
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @ApiModelProperty(value = "储值卡类型* 0: 现金购买  * 1: 积分购买")
    private int cardType;

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        this.cardType = cardType;
    }
}
