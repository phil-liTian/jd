package com.jd.mallcoo.custom.contract.dto.taikoo;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;
import java.util.Date;

public class MemberSynchronizeRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty(value = "昵称",name = "NickName")
    @JsonProperty("NickName")
    private String nickName;

    @ApiModelProperty(value = "合作方,hardcode 可以为AM",name = "Partner")
    @JsonProperty("Partner")
    private String partner;

    @ApiModelProperty(value = "猫酷会员卡类型ID",name = "CardTypeID")
    @JsonProperty("CardTypeID")
    private Long cardTypeID;

    @ApiModelProperty(value = "运通会员等级",name = "AmGrade")
    @JsonProperty("AmGrade")
    private String amGrade;

    @ApiModelProperty(value = "性别 MALE:1/FEMALE:2/PRIVACY:0",name = "Gender")
    @JsonProperty("Gender")
    private Integer gender;

    @ApiModelProperty(value = "生日",name = "Birthday")
    @JsonProperty("Birthday")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private DateTime birthday;

    @ApiModelProperty(value = "省",name = "Province")
    @JsonProperty("Province")
    private String province;

    @ApiModelProperty(value = "市",name = "City")
    @JsonProperty("City")
    private String city;

    @ApiModelProperty(value = "区县",name = "Districts")
    @JsonProperty("Districts")
    private String districts;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getPartner() {
        return partner;
    }

    public void setPartner(String partner) {
        this.partner = partner;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getAmGrade() {
        return amGrade;
    }

    public void setAmGrade(String amGrade) {
        this.amGrade = amGrade;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public DateTime getBirthday() {
        return birthday;
    }

    public void setBirthday(DateTime birthday) {
        this.birthday = birthday;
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

    public String getDistricts() {
        return districts;
    }

    public void setDistricts(String districts) {
        this.districts = districts;
    }

    @Override
    public String validate() {
        return null;
    }

}
