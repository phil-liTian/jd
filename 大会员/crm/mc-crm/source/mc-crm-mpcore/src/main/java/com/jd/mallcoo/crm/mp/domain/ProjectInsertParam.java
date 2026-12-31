package com.jd.mallcoo.crm.mp.domain;

/**
 * 新建项目参数包装类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public class ProjectInsertParam {

    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 会员池id
     */
    private Long memberPoolId;
    /**
     * 积分池id
     */
    private Long bonusPoolId;
    /**
     * 是否是测试
     */
    private Integer isTest;
    /**
     * 项目类型
     */
    private Integer projectType;
    /**
     * 外部关联id
     */
    private String outId;
    /**
     * 项目名称
     */
    private String pjName;
    /**
     * 项目英文名称
     */
    private String pjNameEn;
    /**
     * 地址
     */
    private String address;
    /**
     * 省ID
     */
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
     * LOGO
     */
    private String logo;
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

    /**
     * 会员积分池名称，当选择的集团是【每个项目独享业务池】时需要传入
     */
    private String businessPoolName;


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

    public String getBusinessPoolName() {
        return businessPoolName;
    }

    public void setBusinessPoolName(String businessPoolName) {
        this.businessPoolName = businessPoolName;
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
