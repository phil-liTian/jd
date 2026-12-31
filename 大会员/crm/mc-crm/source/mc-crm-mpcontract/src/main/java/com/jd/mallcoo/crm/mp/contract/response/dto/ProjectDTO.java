package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 项目信息
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "项目信息")
public class ProjectDTO extends DTOBase {
    /**
     * 集团id
     */
    @ApiModelProperty("集团id")
    private Long groupId;
    /**
     * 会员池id
     */
    @ApiModelProperty("会员池id")
    private Long memberPoolId;
    /**
     * 积分池id
     */
    @ApiModelProperty("积分池id")
    private Long bonusPoolId;
    /**
     * 是否是测试
     */
    @ApiModelProperty("是否是测试")
    private Integer isTest;
    /**
     * 项目类型
     */
    @ApiModelProperty("项目类型")
    private Integer projectType;
    /**
     * 外部关联id
     */
    @ApiModelProperty("外部关联id")
    private String outId;
    /**
     * 项目名称
     */
    @ApiModelProperty("项目名称")
    private String pjName;
    /**
     * 项目英文名称
     */
    @ApiModelProperty("项目英文名称")
    private String pjNameEn;
    /**
     * 地址
     */
    @ApiModelProperty("地址")
    private String address;
    /**
     * 省ID
     */
    @ApiModelProperty("省ID")
    private Long provinceId;

    /**
     * 省
     */
    @ApiModelProperty("省")
    private String province;

    /**
     * 市ID
     */
    @ApiModelProperty("市ID")
    private Long cityId;

    /**
     * 市
     */
    @ApiModelProperty("市")
    private String city;

    /**
     * 区ID
     */
    @ApiModelProperty("区ID")
    private Long districtsId;

    /**
     * 区
     */
    @ApiModelProperty("区")
    private String districts;
    /**
     * 联系电话
     */
    @ApiModelProperty("联系电话")
    private String telphone;
    /**
     * LOGO
     */
    @ApiModelProperty("LOGO")
    private String logo;
    /**
     * 简介
     */
    @ApiModelProperty("简介")
    private String pjDesc;

    /**
     * 是否支持国际手机号
     */
    @ApiModelProperty("是否支持国际手机号")
    private Boolean supportInterMobile;

    /**
     * 国际手机代码ID集合（多个用逗号隔开）
     */
    @ApiModelProperty("国际手机代码ID集合")
    private String interMobileList ;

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
