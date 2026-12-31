package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

/**
 * 新增项目参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
@ApiModel(value = "新增项目参数")
public class ProjectInsertRequest {

    /**
     * 集团id
     */
    @Min(1)
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 会员池id
     */
    @Min(1)
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;
    /**
     * 积分池id
     */
    @Min(1)
    @ApiModelProperty(value = "积分池id")
    private Long bonusPoolId;
    /**
     * 是否是测试
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否是测试，取值：0-否,1-是", allowableValues = "0,1")
    private Integer isTest;
    /**
     * 项目类型
     */
    @InList(value = {1, 2, 3, 4, 5})
    @ApiModelProperty(value = "项目类型，取值：1-购物中心,2-写字楼,3-住宅,4-酒店,5-其他", allowableValues = "1,2,3,4,5")
    private Integer projectType;
    /**
     * 外部关联id
     */
    @Length(max = 100)
    @ApiModelProperty(value = "外部关联id，不超过100个字符")
    private String outId;
    /**
     * 项目名称
     */
    @NotBlank
    @Length(max = 25)
    @ApiModelProperty(value = "项目名称，长度为1到25个字符", required = true)
    private String pjName;
    /**
     * 项目英文名称
     */
    @Length(max = 100)
    @ApiModelProperty(value = "项目英文名称，不超过100个字符")
    private String pjNameEn;
    /**
     * 地址
     */
    @NotBlank
    @Length(max = 50)
    @ApiModelProperty(value = "地址，不超过50个字符")
    private String address;
    /**
     * 省ID
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "省ID")
    private Long provinceId;
    /**
     * 省
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "省，不超过20个字符")
    private String province;
    /**
     * 市ID
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "市ID")
    private Long cityId;
    /**
     * 市
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "市，不超过20个字符")
    private String city;
    /**
     * 区ID
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "区ID")
    private Long districtsId;
    /**
     * 区
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "县区，不超过20个字符")
    private String districts;
    /**
     * 联系电话
     */
    @Length(max = 20)
    @ApiModelProperty(value = "联系电话，不超过20个字符")
    private String telphone;
    /**
     * LOGO
     */
    @Length(max = 100)
    @ApiModelProperty(value = "LOGO，不超过100个字符")
    private String logo;
    /**
     * 简介
     */
    @Length(max = 150)
    @ApiModelProperty(value = "简介，不超过150个字符")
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

    /**
     * 会员积分池名称，当选择的集团是【每个项目独享业务池】时需要传入
     */
    @Length(max = 25)
    @ApiModelProperty(value = "会员积分池名称，当选择的集团是【每个项目独享业务池】时需要传入，不超过25个字符")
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
