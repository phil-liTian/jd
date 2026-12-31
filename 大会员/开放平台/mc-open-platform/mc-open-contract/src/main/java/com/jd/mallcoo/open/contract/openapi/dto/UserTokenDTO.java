package com.jd.mallcoo.open.contract.openapi.dto;

import java.time.LocalDateTime;

public class UserTokenDTO {

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserId;

    /**
     * 用户Token
     */
    private String userToken;

    /**
     * 过期时间（单位：分钟）
     */
    private Long expires;

    /**
     * 用户昵称
     */
    private String nickName;

    /**
     * 姓名
     */
    private String userName;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 手机号码
     */
    private String wxOpenId;

    /**
     * 头像地址
     */
    private String avatar;

    /**
     * 性别 （1：男，2：女，0：未知）
     */
    private Integer gender;

    /**
     * 生日
     */
    private String birthDay;

    /**
     * 年龄
     */
    private Integer age;

    /**
     * 国际电话区号【当手机号为非中国大陆手机号时，此字段有值】
     */
    private String internationalMobileCode;

    /**
     * 用户注册时间
     */
    private LocalDateTime userCreateTime;

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }

    public String getUserToken() {
        return userToken;
    }

    public void setUserToken(String userToken) {
        this.userToken = userToken;
    }

    public Long getExpires() {
        return expires;
    }

    public void setExpires(Long expires) {
        this.expires = expires;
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

    public String getWxOpenId() {
        return wxOpenId;
    }

    public void setWxOpenId(String wxOpenId) {
        this.wxOpenId = wxOpenId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getBirthDay() {
        return birthDay;
    }

    public void setBirthDay(String birthDay) {
        this.birthDay = birthDay;
    }

    public Integer getAge() {
        return age;
    }

    public void setAge(Integer age) {
        this.age = age;
    }

    public String getInternationalMobileCode() {
        return internationalMobileCode;
    }

    public void setInternationalMobileCode(String internationalMobileCode) {
        this.internationalMobileCode = internationalMobileCode;
    }

    public LocalDateTime getUserCreateTime() {
        return userCreateTime;
    }

    public void setUserCreateTime(LocalDateTime userCreateTime) {
        this.userCreateTime = userCreateTime;
    }
}
