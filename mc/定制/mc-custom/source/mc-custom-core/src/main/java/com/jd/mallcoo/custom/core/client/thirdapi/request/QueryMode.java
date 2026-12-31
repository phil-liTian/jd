package com.jd.mallcoo.custom.core.client.thirdapi.request;

public class QueryMode {
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员编号
     */
    private String cardNo;

    /**
     * 显示的卡号
     */
    private String displayCardNo;

    /**
     * 身份证
     */
    private String iDCard;

    /**
     * openid
     */
    private String openId;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getDisplayCardNo() {
        return displayCardNo;
    }

    public void setDisplayCardNo(String displayCardNo) {
        this.displayCardNo = displayCardNo;
    }

    public String getiDCard() {
        return iDCard;
    }

    public void setiDCard(String iDCard) {
        this.iDCard = iDCard;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }
}
