package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class BaseUserInfoResponse {
    @JsonProperty("Subscribe")
    private Integer subscribe;

    @JsonProperty("Language")
    private String language;

    @JsonProperty("Subscribe_time")
    private Long subscribe_time;

    @JsonProperty("Remark")
    private String remark;

    @JsonProperty("GroupID")
    private Integer groupID;

    @JsonProperty("OpenID")
    private String openID;
    @JsonProperty("nickName")

    private String nickName;
    @JsonProperty("Sex")

    private Integer sex;
    @JsonProperty("Province")

    private String province;
    @JsonProperty("City")

    private String city;
    @JsonProperty("Country")

    private String country;
    @JsonProperty("HeadImgUrl")

    private String headImgUrl;
    @JsonProperty("Privilege")

    private List<String> privilege;
    @JsonProperty("Unionid")

    private String unionid;
    @JsonProperty("Mobile")

    private String mobile;
    @JsonProperty("UserName")

    private String userName;
    @JsonProperty("PersonBirthday")

    private String personBirthday;
    @JsonProperty("CertNo")

    private String certNo;
    @JsonProperty("CertType")

    private String certType;
    @JsonProperty("IsStudentCertified")

    private String isStudentCertified;
    @JsonProperty("UserType")

    private String userType;
    @JsonProperty("UserStatus")

    private String userStatus;
    @JsonProperty("IsCertified")

    private String isCertified;

    public Integer getSubscribe() {
        return subscribe;
    }

    public void setSubscribe(Integer subscribe) {
        this.subscribe = subscribe;
    }

    public String getLanguage() {
        return language;
    }

    public void setLanguage(String language) {
        this.language = language;
    }

    public Long getSubscribe_time() {
        return subscribe_time;
    }

    public void setSubscribe_time(Long subscribe_time) {
        this.subscribe_time = subscribe_time;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Integer getGroupID() {
        return groupID;
    }

    public void setGroupID(Integer groupID) {
        this.groupID = groupID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public Integer getSex() {
        return sex;
    }

    public void setSex(Integer sex) {
        this.sex = sex;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getHeadImgUrl() {
        return headImgUrl;
    }

    public void setHeadImgUrl(String headImgUrl) {
        this.headImgUrl = headImgUrl;
    }

    public List<String> getPrivilege() {
        return privilege;
    }

    public void setPrivilege(List<String> privilege) {
        this.privilege = privilege;
    }

    public String getUnionid() {
        return unionid;
    }

    public void setUnionid(String unionid) {
        this.unionid = unionid;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getPersonBirthday() {
        return personBirthday;
    }

    public void setPersonBirthday(String personBirthday) {
        this.personBirthday = personBirthday;
    }

    public String getCertNo() {
        return certNo;
    }

    public void setCertNo(String certNo) {
        this.certNo = certNo;
    }

    public String getCertType() {
        return certType;
    }

    public void setCertType(String certType) {
        this.certType = certType;
    }

    public String getIsStudentCertified() {
        return isStudentCertified;
    }

    public void setIsStudentCertified(String isStudentCertified) {
        this.isStudentCertified = isStudentCertified;
    }

    public String getUserType() {
        return userType;
    }

    public void setUserType(String userType) {
        this.userType = userType;
    }

    public String getUserStatus() {
        return userStatus;
    }

    public void setUserStatus(String userStatus) {
        this.userStatus = userStatus;
    }

    public String getIsCertified() {
        return isCertified;
    }

    public void setIsCertified(String isCertified) {
        this.isCertified = isCertified;
    }
}
