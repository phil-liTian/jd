package com.jd.mallcoo.crm.mp.domain;

/**
 * 项目简单类，用于列表显示
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public class ProjectSimple {

    /**
     * 项目id
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目名称
     */
    private String pjName;
    /**
     * 项目英文名称
     */
    private String pjNameEn;
    /**
     * 集团名称
     */
    private String groupName;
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
     * 项目类型
     */
    private Integer projectType;
    /**
     * 是否是测试
     */
    private Integer isTest;
    /**
     * 状态
     */
    private Integer bizStatus;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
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

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
