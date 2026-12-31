package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class RegisterByLoginIdTypePara extends XingHeBasePara{
    /**
     * 用户状态，可选值为W1关注(仅限微信使用), W2正常, W3取消, W4待注册 (默认W2)
     */
    @JsonProperty("Status")
    private String status;

    /**
     * 登录密码
     */
    @JsonProperty("Password")
    private String password;

    /**
     * 支付密码
     */
    @JsonProperty("PayPassword")
    private String payPassword;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    private String email;

    /**
     * 用户姓名
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 证件类型，身份证为CRET_NO
     */
    @JsonProperty("IdType")
    private String idType;

    /**
     * 证件号码
     */
    @JsonProperty("IdNo")
    private String idNo;

    /**
     * 生日，格式为yyyyMMdd
     */
    @JsonProperty("Birthday")
    private int birthday;

    /**
     * 是否分配主卡，可选值为P：分配主卡，空：不分配主卡
     */
    @JsonProperty("DefaultCardType")
    private String defaultCardType;

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getPayPassword() {
        return payPassword;
    }

    public void setPayPassword(String payPassword) {
        this.payPassword = payPassword;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIdType() {
        return idType;
    }

    public void setIdType(String idType) {
        this.idType = idType;
    }

    public String getIdNo() {
        return idNo;
    }

    public void setIdNo(String idNo) {
        this.idNo = idNo;
    }

    public int getBirthday() {
        return birthday;
    }

    public void setBirthday(int birthday) {
        this.birthday = birthday;
    }

    public String getDefaultCardType() {
        return defaultCardType;
    }

    public void setDefaultCardType(String defaultCardType) {
        this.defaultCardType = defaultCardType;
    }
}
