package com.jd.mallcoo.crm.domain;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.jd.mallcoo.crm.pojo.Project;
import io.swagger.annotations.ApiModelProperty;

public class ResProjectEntity {
    /**
     * 项目Id
     */
    @TableField("id")
    private Long id;

    /**
     * 集团Id
     */
    @TableField("group_id")
    private Long groupId;
    /**
     * 集团名称
     */
    @TableField("group_name")
    private String groupName;
    /**
     * 项目类型 0:未配置|1:购物中心|2:写字楼|3:住宅|4:酒店|5:其他|
     */
    @TableField("project_type")
    private String projectType;
    /**
     * 项目名称
     */
    @TableField("pj_name")
    private String pjName;

    /**
     * 项目英文名称
     */
    @TableField("pj_name_en")
    private String pjNameEn;
    /**
     * 联系电话
     */
    @TableField("telphone")
    private String telphone;

    /**
     * logo
     */
    @TableField("logo")
    private String logo;
    /**
     * 地址
     */
    @TableField("address")
    private String address;
    /**
     * 省ID
     */
    @TableField("province_id")
    private Long provinceId;

    /**
     * 省
     */
    @TableField("province")
    private String province;

    /**
     * 市ID
     */
    @TableField("city_id")
    private Long cityId;

    /**
     * 市
     */
    @TableField("city")
    private String city;

    /**
     * 区Id
     */
    @TableField("districts_id")
    private Long districtsId;

    /**
     * 区
     */
    @TableField("districts")
    private String districts;
    /**
     * 简介
     */
    @TableField("pj_desc")
    private String pjDesc;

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

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getProjectType() {
        return projectType;
    }

    public void setProjectType(String projectType) {
        this.projectType = projectType;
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

    public String getPjDesc() {
        return pjDesc;
    }

    public void setPjDesc(String pjDesc) {
        this.pjDesc = pjDesc;
    }

}
