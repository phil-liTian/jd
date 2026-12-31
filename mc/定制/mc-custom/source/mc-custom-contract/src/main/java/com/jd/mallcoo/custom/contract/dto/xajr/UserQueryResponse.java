package com.jd.mallcoo.custom.contract.dto.xajr;

public class UserQueryResponse {
    private String memberId;
    private String mobile;
    private String bindOpenId;
    private String bindUnionId;
    //            private String bindInfo": null,
    private String avatarUrl;
    private String nickName;
    private Integer gender;
    private String province;
    private String country;
    private String city;
    private String channel;
    private String idCardNo;
    private String source;

    public String getMemberId() {
        return memberId;
    }

    public void setMemberId(String memberId) {
        this.memberId = memberId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBindOpenId() {
        return bindOpenId;
    }

    public void setBindOpenId(String bindOpenId) {
        this.bindOpenId = bindOpenId;
    }

    public String getBindUnionId() {
        return bindUnionId;
    }

    public void setBindUnionId(String bindUnionId) {
        this.bindUnionId = bindUnionId;
    }

    public String getAvatarUrl() {
        return avatarUrl;
    }

    public void setAvatarUrl(String avatarUrl) {
        this.avatarUrl = avatarUrl;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getIdCardNo() {
        return idCardNo;
    }

    public void setIdCardNo(String idCardNo) {
        this.idCardNo = idCardNo;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }
}
