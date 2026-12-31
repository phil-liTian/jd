package com.jd.mallcoo.custom.contract.response.xingheCZK;

public class NewBindCardRes extends XingHeBaseRes{
    /**
     * 卡面值，单位为分
     */
    private String cardAmount;

    /**
     * 激活渠道
     * WEB-管理系统团购激活
     * CUL-门店POS激活
     */
    private String inputChannel;

    /**
     * 是否首次绑定
     * Y:首次绑定
     * N:非首次绑定
     */
    private String isFirstBind;

    public String getCardAmount() {
        return cardAmount;
    }

    public void setCardAmount(String cardAmount) {
        this.cardAmount = cardAmount;
    }

    public String getInputChannel() {
        return inputChannel;
    }

    public void setInputChannel(String inputChannel) {
        this.inputChannel = inputChannel;
    }

    public String getIsFirstBind() {
        return isFirstBind;
    }

    public void setIsFirstBind(String isFirstBind) {
        this.isFirstBind = isFirstBind;
    }

}
