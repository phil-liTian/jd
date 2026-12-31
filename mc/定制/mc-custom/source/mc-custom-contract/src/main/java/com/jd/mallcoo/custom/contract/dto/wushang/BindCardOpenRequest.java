package com.jd.mallcoo.custom.contract.dto.wushang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;

public class BindCardOpenRequest extends BaseMallIDRequest {
    private String mobile;
    private String idCard;
    private String openId;
    private String userName;
    private Integer gender;
    private String birthday;
    private String province;
    private String city;
    private String districts;
    private String address;


    public String getMobile() {
        return this.mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getIdCard() {
        return this.idCard;
    }

    public void setIdCard(String idCard) {
        this.idCard = idCard;
    }

    public String getOpenId() {
        return this.openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }


    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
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

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    @Override
    public String validate() {
        if(StrUtil.isBlank(mobile)){
            return "手机号码不能为空";
        }
        if(StrUtil.isBlank(idCard)){
            return "身份证不能为空";
        }
        if(StrUtil.isBlank(userName)){
            return "用户名不能为空";
        }
        if(gender==null){
            return "性别不能为空";
        }
        if(StrUtil.isBlank(birthday)){
            return "生日不能为空";
        }
        if(StrUtil.isBlank(province)){
            return "省份不能为空";
        }
        if(StrUtil.isBlank(city)){
            return "城市不能为空";
        }
        if(StrUtil.isBlank(districts)){
            return "行政区不能为空";
        }

        // if(StrUtil.isBlank(openId)){
        //     return "OpenId不能为空";
        // }
        return super.validate();
    }


}
