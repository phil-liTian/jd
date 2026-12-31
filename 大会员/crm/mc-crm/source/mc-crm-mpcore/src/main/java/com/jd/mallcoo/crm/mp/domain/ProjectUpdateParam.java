package com.jd.mallcoo.crm.mp.domain;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public class ProjectUpdateParam {
    /**
     * 项目id
     */
    private Long id;
    /**
     * 项目名称
     */
    private String pjName;
    /**
     * 项目类型
     */
    private Integer projectType;
    /**
     * 地址
     */
    private String address;
    /**
     * 省ID
     */
    @Min(0)
    @ApiModelProperty(value = "省ID")
    private Long provinceId;
    /**
     * 省
     */
    private String province;
    /**
     * 市ID
     */
    private Long cityId;
    /**
     * 市
     */
    private String city;
    /**
     * 区ID
     */
    private Long districtsId;
    /**
     * 区
     */
    private String districts;
    /**
     * 联系电话
     */
    private String telphone;
    /**
     * 简介
     */
    private String pjDesc;

    /**
     * 是否支持国际手机号
     */
    private Boolean supportInterMobile;

    /**
     * 国际手机代码ID集合（多个用逗号隔开）
     */
    private String interMobileList ;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Long getProvinceId() {
        return provinceId;
    }

    public void setProvinceId(Long provinceId) {
        this.provinceId = provinceId;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public Long getCityId() {
        return cityId;
    }

    public void setCityId(Long cityId) {
        this.cityId = cityId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public Long getDistrictsId() {
        return districtsId;
    }

    public void setDistrictsId(Long districtsId) {
        this.districtsId = districtsId;
    }

    public String getDistricts() {
        return districts;
    }

    public void setDistricts(String districts) {
        this.districts = districts;
    }

    public String getTelphone() {
        return telphone;
    }

    public void setTelphone(String telphone) {
        this.telphone = telphone;
    }

    public String getPjDesc() {
        return pjDesc;
    }

    public void setPjDesc(String pjDesc) {
        this.pjDesc = pjDesc;
    }

    public Boolean getSupportInterMobile() {
        return supportInterMobile;
    }

    public void setSupportInterMobile(Boolean supportInterMobile) {
        this.supportInterMobile = supportInterMobile;
    }

    public String getInterMobileList() {
        return interMobileList;
    }

    public void setInterMobileList(String interMobileList) {
        this.interMobileList = interMobileList;
    }
}
