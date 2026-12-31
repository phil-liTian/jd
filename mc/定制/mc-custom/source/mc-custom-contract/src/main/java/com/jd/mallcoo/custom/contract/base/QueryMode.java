package com.jd.mallcoo.custom.contract.base;

public class QueryMode {

    /**
     * 手机号
     **/
    public String Mobile;

    /**
     * 会员编号
     **/
    public String CardNo;

    /**
     * 显示的卡号
     **/
    public String DisplayCardNo;

    /**
     * 身份证
     **/
    public String IDCard;

    /**
     * openid
     **/
    public String OpenId;

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getDisplayCardNo() {
        return DisplayCardNo;
    }

    public void setDisplayCardNo(String displayCardNo) {
        DisplayCardNo = displayCardNo;
    }

    public String getIDCard() {
        return IDCard;
    }

    public void setIDCard(String IDCard) {
        this.IDCard = IDCard;
    }

    public String getOpenId() {
        return OpenId;
    }

    public void setOpenId(String openId) {
        OpenId = openId;
    }
}
