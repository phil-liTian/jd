package com.jd.mallcoo.custom.contract.dto.xgll;

public class XGLLUserDataResponse {

    /**
     * 用户的唯一标识
     */
    private String sub;
    /**
     * 用户的显示名称
     */
    private String name;
    /**
     * 用户的名字
     */
    private String given_name;
    /**
     * 用户的姓氏
     */
    private String family_name;
    /**
     * 用户首选的用户名
     */
    private String preferred_username;
    /**
     * 用户的电子邮件地址
     */
    private String email;
    /**
     * 用户的电子邮件地址是否经过验证
     */
    private Boolean email_verified;
    /**
     * 用户等级
     */
    private String level;
    /**
     * 用户电话
     */
    private String phone_number;
    /**
     * 用户电话是否经过验证
     */
    private Boolean phone_number_verified;
    /**
     * 用户的地址信息
     */
    private String address;
    /**
     * 会员号
     */
    private String gcNo;
    /**
     * 积分余额
     */
    private Double points;

    public String getSub() {
        return sub;
    }

    public void setSub(String sub) {
        this.sub = sub;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getGiven_name() {
        return given_name;
    }

    public void setGiven_name(String given_name) {
        this.given_name = given_name;
    }

    public String getFamily_name() {
        return family_name;
    }

    public void setFamily_name(String family_name) {
        this.family_name = family_name;
    }

    public String getPreferred_username() {
        return preferred_username;
    }

    public void setPreferred_username(String preferred_username) {
        this.preferred_username = preferred_username;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Boolean getEmail_verified() {
        return email_verified;
    }

    public void setEmail_verified(Boolean email_verified) {
        this.email_verified = email_verified;
    }

    public String getLevel() {
        return level;
    }

    public void setLevel(String level) {
        this.level = level;
    }

    public String getPhone_number() {
        return phone_number;
    }

    public void setPhone_number(String phone_number) {
        this.phone_number = phone_number;
    }

    public Boolean getPhone_number_verified() {
        return phone_number_verified;
    }

    public void setPhone_number_verified(Boolean phone_number_verified) {
        this.phone_number_verified = phone_number_verified;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getGcNo() {
        return gcNo;
    }

    public void setGcNo(String gcNo) {
        this.gcNo = gcNo;
    }

    public Double getPoints() {
        return points;
    }

    public void setPoints(Double points) {
        this.points = points;
    }
}
