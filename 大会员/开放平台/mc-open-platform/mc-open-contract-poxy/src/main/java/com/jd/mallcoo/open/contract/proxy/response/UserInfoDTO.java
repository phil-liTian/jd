package com.jd.mallcoo.open.contract.proxy.response;

import java.time.LocalDateTime;

/**
 * C端用户信息
 *
 * @author zhangzhiheng19
 */
public class UserInfoDTO {

    /**
     * 用户id
     */
    private Long id;

    /**
     * 用户状态
     */
    private Integer status;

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
     * 性别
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
     * 用户注册时间
     */
    private LocalDateTime userCreateTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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

    public LocalDateTime getUserCreateTime() {
        return userCreateTime;
    }

    public void setUserCreateTime(LocalDateTime userCreateTime) {
        this.userCreateTime = userCreateTime;
    }
}
