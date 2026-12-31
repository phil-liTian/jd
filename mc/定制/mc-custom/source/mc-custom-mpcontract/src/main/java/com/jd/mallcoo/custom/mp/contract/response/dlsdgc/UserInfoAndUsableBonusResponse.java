package com.jd.mallcoo.custom.mp.contract.response.dlsdgc;


import io.swagger.annotations.ApiModelProperty;


public class UserInfoAndUsableBonusResponse {

    @ApiModelProperty(value = "可用积分")
    private Double usableBonus;
    /**
     * 昵称
     */
    @ApiModelProperty(value = "昵称")
    private String nickName;

    /**
     *
     */
    @ApiModelProperty(value = "姓名")
    private String userName;

    /**
     * 手机（登录账号）
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "UID")
    private long userID;

    /**
     * 当前会员卡名称（等级）
     */
    @ApiModelProperty(value = "CardTitle")
    private String cardTitle;
    /**
     * 卡号 （会员卡卡号）
     */

    @ApiModelProperty(value = "CardNo")
    private String cardNo;

    public Double getUsableBonus() {
        return usableBonus;
    }

    public void setUsableBonus(Double usableBonus) {
        this.usableBonus = usableBonus;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
