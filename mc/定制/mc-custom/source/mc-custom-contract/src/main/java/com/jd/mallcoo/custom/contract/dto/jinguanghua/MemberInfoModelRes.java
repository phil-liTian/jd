package com.jd.mallcoo.custom.contract.dto.jinguanghua;

import com.fasterxml.jackson.annotation.JsonProperty;

public class MemberInfoModelRes {

    /**
     * UID
     */
    private long uid;

    /**
     * 会员编号
     */
    private String cardNo;

    /**
     * 显示的卡号
     */
    private String displayCardNo;

    /**
     * 会员卡等级
     */
    private String vipGrade;

    /**
     * 会员卡等级名称
     */
    private String vipGradeName;

    /**
     * 姓名
     */
    private String userName;


    private Integer cardTypeID;

    /**
     * 会员卡等级0~20
     */
    private int cardLevel;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 性别（未知|0 男性|1 女性|2）
     */
    private int gender;

    /**
     * 可用积分
     */
    private double bonus;

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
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

    public String getVipGrade() {
        return vipGrade;
    }

    public void setVipGrade(String vipGrade) {
        this.vipGrade = vipGrade;
    }

    public String getVipGradeName() {
        return vipGradeName;
    }

    public void setVipGradeName(String vipGradeName) {
        this.vipGradeName = vipGradeName;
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

    public int getGender() {
        return gender;
    }

    public void setGender(int gender) {
        this.gender = gender;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }
}
