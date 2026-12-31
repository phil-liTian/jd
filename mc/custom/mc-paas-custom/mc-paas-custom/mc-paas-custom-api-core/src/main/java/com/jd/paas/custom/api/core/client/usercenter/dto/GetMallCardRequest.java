package com.jd.paas.custom.api.core.client.usercenter.dto;

public class GetMallCardRequest {
    public GetMallCardRequest(){

    }

    public GetMallCardRequest(long mallID, long userID) {
        this.mallID = mallID;
        this.userID = userID;
        this.iSRealBonus = false;
        this.isCardDegree = false;
        this.isOnlyThirdCRM = false;
        this.isDynamicCode = true;
    }

    public GetMallCardRequest(long mallID, long userID,boolean iSRealBonus) {
        this.mallID = mallID;
        this.userID = userID;
        this.iSRealBonus = iSRealBonus;
        this.isCardDegree = false;
        this.isOnlyThirdCRM = false;
        this.isDynamicCode = true;
    }

    public GetMallCardRequest(long mallID, long userID, String cardNO, String mobile) {
        this.mallID = mallID;
        this.userID = userID;
        this.cardNO = cardNO;
        this.mobile = mobile;
        this.iSRealBonus = false;
        this.isCardDegree = false;
        this.isOnlyThirdCRM = false;
        this.isDynamicCode = true;
    }

    public GetMallCardRequest(long mallID, long userID, String cardNO, String mobile,boolean iSRealBonus) {
        this.mallID = mallID;
        this.userID = userID;
        this.cardNO = cardNO;
        this.mobile = mobile;
        this.iSRealBonus = iSRealBonus;
        this.isCardDegree = false;
        this.isOnlyThirdCRM = false;
        this.isDynamicCode = true;
    }

    /**
     * 商场ID
     */
    private long mallID;

    /**
     * 用户ID
     */
    private long userID;

    /**
     * 卡号
     */
    private String cardNO;

    /**
     * 手机
     */
    private String mobile;

    /**
     * 是否获取实时积分
     */
    private boolean iSRealBonus;

    /**
     * 是否获取会员卡升降级信息
     */
    private boolean isCardDegree;

    /**
     * 是否只返回第三方CRM数据
     */
    private boolean isOnlyThirdCRM;

    /**
     * 是否返回动态二维码
     */
    private boolean isDynamicCode;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public boolean isiSRealBonus() {
        return iSRealBonus;
    }

    public void setiSRealBonus(boolean iSRealBonus) {
        this.iSRealBonus = iSRealBonus;
    }

    public boolean isCardDegree() {
        return isCardDegree;
    }

    public void setCardDegree(boolean isCardDegree) {
        this.isCardDegree = isCardDegree;
    }

    public boolean isOnlyThirdCRM() {
        return isOnlyThirdCRM;
    }

    public void setOnlyThirdCRM(boolean isOnlyThirdCRM) {
        this.isOnlyThirdCRM = isOnlyThirdCRM;
    }

    public boolean isDynamicCode() {
        return isDynamicCode;
    }

    public void setDynamicCode(boolean isDynamicCode) {
        this.isDynamicCode = isDynamicCode;
    }

}
