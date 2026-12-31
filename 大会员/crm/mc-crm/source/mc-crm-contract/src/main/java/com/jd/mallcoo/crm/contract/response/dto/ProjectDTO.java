package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

public class ProjectDTO {
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 集团Id
     */
    @ApiModelProperty(value = "集团Id")
    private Long groupId;

    /**
     * 会员池Id
     */
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 积分池Id
     */
    @ApiModelProperty(value = "积分池Id")
    private Long bonusPoolId;

    /**
     * 是否测试项目 0:否|1:是
     */
    @ApiModelProperty(value = "是否测试项目")
    private Integer isTest;

    /**
     * 项目类型 0:未配置|1:购物中心|2:写字楼|3:住宅|4:酒店|5:其他|
     */
    @ApiModelProperty(value = "项目类型")
    private Integer projectType;

    /**
     * 外部关联Id
     */
    @ApiModelProperty(value = "外部关联Id")
    private String outId;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String pjName;

    /**
     * 项目英文名称
     */
    @ApiModelProperty(value = "项目英文名称")
    private String pjNameEn;

    /**
     * 地址
     */
    @ApiModelProperty(value = "地址")
    private String address;

    /**
     * 省ID
     */
    @ApiModelProperty(value = "provinceId")
    private Long provinceId;

    /**
     * 省
     */
    @ApiModelProperty(value = "province")
    private String province;

    /**
     * 市ID
     */
    @ApiModelProperty(value = "市ID")
    private Long cityId;

    /**
     * 市
     */
    @ApiModelProperty(value = "市")
    private String city;

    /**
     * 区Id
     */
    @ApiModelProperty(value = "区Id")
    private Long districtsId;

    /**
     * 区
     */
    @ApiModelProperty(value = "区")
    private String districts;

    /**
     * 联系电话
     */
    @ApiModelProperty(value = "联系电话")
    private String telphone;

    /**
     * logo
     */
    @ApiModelProperty(value = "logo")
    private String logo;

    /**
     * 简介
     */
    @ApiModelProperty(value = "简介")
    private String pjDesc;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public String getOutId() {
        return outId;
    }

    public void setOutId(String outId) {
        this.outId = outId;
    }

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
    }

    public String getPjNameEn() {
        return pjNameEn;
    }

    public void setPjNameEn(String pjNameEn) {
        this.pjNameEn = pjNameEn;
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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPjDesc() {
        return pjDesc;
    }

    public void setPjDesc(String pjDesc) {
        this.pjDesc = pjDesc;
    }
}
