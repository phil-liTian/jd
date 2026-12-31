package com.jd.mallcoo.custom.mp.contract.request.henglong.zhuoyue;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-03-29
 * 卓越用户和会员信息
 */
public class UserAndMallCardModel {
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;
    /**
     * 昵称
     */
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 性别
     */
    @JsonProperty("Gender")
    private String gender;
    /**
     * 年龄
     */
    @JsonProperty("Age")
    private int age;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 出生日期
     */
    @JsonProperty("Birthday")
    private LocalDateTime birthday;
    /**
     * 证件类型
     */
    @JsonProperty("CredentialsType")
    private String credentialsType;
    /**
     * 证件号码
     */
    @JsonProperty("Credentials")
    private  String credentials;
    /**
     * 邮箱
     */
    @JsonProperty("Email")
    private  String email;
    /**
     * 车牌号
     */
    @JsonProperty("CarNO")
    private  String carNo;
    /**
     * 地址
     */
    @JsonProperty("Address")
    private String address;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private long userId;
    /**
     * 注册时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("ApplyTime")
    private LocalDateTime applyTime;
    /**
     * 开卡来源
     */
    @JsonProperty("SourceMallName")
    private String sourceMallName;
    /**
     * 卡等级
     */
    @JsonProperty("CardTitle")
    private String cardTitle;
    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private  Double bonus;
    /**
     * 会员状态
     */
    @JsonProperty("CardStatus")
    private boolean cardStatus;
    /**
     * 会员卡号
     */
    @JsonProperty("CardMessage")
    private String cardMessage;
    /**
     * 最后一次升降级时间
     */
    @JsonProperty("LastGradeTime")
    private LocalDateTime lastGradeTime;
    /**
     * 最后一次消费时间
     */
    @JsonProperty("LastConsumeTime")
    private  LocalDateTime lastConsumeTime;
    /**
     * 消费金额
     */
    @JsonProperty("LastConsumeMallName")
    private String  lastConsumeMallName;
    /**
     * 卡等级ID
     */
    @JsonProperty("CardTypeID")
    private Integer cardTypeID;
    /**
     * 备注
     */
    @JsonProperty("MemberRemarks")
    private String memberRemarks;

    public String getMemberRemarks() {
        return memberRemarks;
    }

    public void setMemberRemarks(String memberRemarks) {
        this.memberRemarks = memberRemarks;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public LocalDateTime getLastConsumeTime() {
        return lastConsumeTime;
    }

    public void setLastConsumeTime(LocalDateTime lastConsumeTime) {
        this.lastConsumeTime = lastConsumeTime;
    }

    public String getLastConsumeMallName() {
        return lastConsumeMallName;
    }

    public void setLastConsumeMallName(String lastConsumeMallName) {
        this.lastConsumeMallName = lastConsumeMallName;
    }

    public String getCardMessage() {
        return cardMessage;
    }

    public void setCardMessage(String cardMessage) {
        this.cardMessage = cardMessage;
    }

    public boolean isCardStatus() {
        return cardStatus;
    }

    public void setCardStatus(boolean cardStatus) {
        this.cardStatus = cardStatus;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }

    public int getAge() {
        return age;
    }

    public void setAge(int age) {
        this.age = age;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDateTime birthday) {
        this.birthday = birthday;
    }

    public String getCredentialsType() {
        return credentialsType;
    }

    public void setCredentialsType(String credentialsType) {
        this.credentialsType = credentialsType;
    }

    public String getCredentials() {
        return credentials;
    }

    public void setCredentials(String credentials) {
        this.credentials = credentials;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public String getSourceMallName() {
        return sourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        this.sourceMallName = sourceMallName;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getLastGradeTime() {
        return lastGradeTime;
    }

    public void setLastGradeTime(LocalDateTime lastGradeTime) {
        this.lastGradeTime = lastGradeTime;
    }
}
