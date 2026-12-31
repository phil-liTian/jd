package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.context.properties.bind.DefaultValue;

import javax.validation.constraints.Email;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@ApiModel("会员资料更新")
public class UserInfoUpdateRequest {
    /**
     * 用户资料id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户资料id", required = true)
    private Long id;

    /**
     * 姓名
     */
    @Length(max = 20)
    @ApiModelProperty(value = "姓名，不超过20个字符")
    private String userName;
    /**
     * 性别 0:未配置|1:男|2:女|
     */
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "性别，0:未配置|1:男|2:女")
    private Integer gender;
    /**
     * 年龄
     */
    @Range(min = 0, max = 200)
    @ApiModelProperty(value = "年龄，取值范围：0到200")
    private Integer age;

    /**
     * 生日
     */
    @ApiModelProperty(value = "生日")
    private LocalDate birthday;

    /**
     * 身份证号
     */
    @Length(max = 30)
    @ApiModelProperty(value = "身份证号")
    private String idNum;

    /**
     * 邮箱
     */
    @Email
    @ApiModelProperty(value = "邮箱")
    private String email;

    /**
     * 学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密
     */
    @ApiModelProperty(value = "学历，0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密")
    private Integer education;

    /**
     * 婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|
     */
    @ApiModelProperty(value = "婚姻状况 0:未配置|1:未婚|2:已婚|3:保密")
    private Integer marital;

    /**
     * 是否有子女 0:未配置|1:是|2:否|3:保密|
     */
    @ApiModelProperty(value = "是否有子女 0:未配置|1:是|2:否|3:保密")
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @Range(min = 0, max = 99)
    @ApiModelProperty(value = "子女个数，取值范围：0到99")
    private Integer childrenCount;

    /**
     * 省ID
     */
    @ApiModelProperty(value = "省ID")
    private Long provinceId;

    /**
     * 省
     */
    @Length(max = 20)
    @ApiModelProperty(value = "省")
    private String province;

    /**
     * 市ID
     */
    @ApiModelProperty(value = "市ID")
    private Long cityId;

    /**
     * 市
     */
    @Length(max = 20)
    @ApiModelProperty(value = "市")
    private String city;

    /**
     * 区ID
     */
    @ApiModelProperty(value = "区ID")
    private Long districtsId;

    /**
     * 区
     */
    @Length(max = 20)
    @ApiModelProperty(value = "区")
    private String districts;

    /**
     * 详细地址
     */
    @Length(max = 100)
    @ApiModelProperty(value = "详细地址")
    private String address;

    /**
     * 职业
     */
    @Length(max = 20)
    @ApiModelProperty(value = "职业")
    private String business;

    /**
     * 收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密
     */
    @ApiModelProperty(value = "收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密")
    private Integer income;

    /**
     * 交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|
     */
    @ApiModelProperty(value = "交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行")
    private Integer conveyance;

    /**
     * 微信号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "微信号")
    private String wechat;

    /**
     * 推荐人
     */
    @Length(max = 20)
    @ApiModelProperty(value = "推荐人")
    private String reference;

    /**
     * 授权码
     */
    @Length(max = 20)
    @ApiModelProperty(value = "授权码")
    private String inviteCode;

    /**
     * 业务爱好
     */
    @ApiModelProperty(value = "业务爱好")
    private List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    @Length(max = 30)
    @ApiModelProperty(value = "第三方卡号")
    private String thirdCardNo;

    /**
     * 是否接受邮递 0:未配置|1:否|2:是
     */
    @ApiModelProperty(value = "是否接受邮递 0:未配置|1:否|2:是")
    private Integer isPostal;

    /**
     * 车牌号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "车牌号")
    private String carNo;

    /**
     * 证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他
     */
    @ApiModelProperty(value = "证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他")
    private Integer credentialsType;

    /**
     * 证件号
     */
    @Length(max = 30)
    @ApiModelProperty(value = "证件号")
    private String credentials;

    /**
     * 子女生日1
     */
    @ApiModelProperty(value = "子女生日1")
    private LocalDate childBirthday1;

    /**
     * 子女生日2
     */
    @ApiModelProperty(value = "子女生日2")
    private LocalDate childBirthday2;

    /**
     * 子女生日3
     */
    @ApiModelProperty(value = "子女生日3")
    private LocalDate childBirthday3;

    /**
     * 关注信息
     */
    @ApiModelProperty(value = "子女生日3")
    private List<Integer> focusInfoList;

    /**
     * 接受信息方式
     */
    @ApiModelProperty(value = "接受信息方式")
    private List<Integer> acceptInfoTypeList;

    /**
     * 购物喜好
     */
    @ApiModelProperty(value = "购物喜好")
    private List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     */
    @ApiModelProperty(value = "活动喜好")
    private List<Integer> activeInterestList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Integer getAge() {
        return age;
    }

    public void setAge(Integer age) {
        this.age = age;
    }

    public LocalDate getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.birthday = birthday;
    }

    public String getIdNum() {
        return idNum;
    }

    public void setIdNum(String idNum) {
        this.idNum = idNum;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getEducation() {
        return education;
    }

    public void setEducation(Integer education) {
        this.education = education;
    }

    public Integer getMarital() {
        return marital;
    }

    public void setMarital(Integer marital) {
        this.marital = marital;
    }

    public Integer getHasChildren() {
        return hasChildren;
    }

    public void setHasChildren(Integer hasChildren) {
        this.hasChildren = hasChildren;
    }

    public Integer getChildrenCount() {
        return childrenCount;
    }

    public void setChildrenCount(Integer childrenCount) {
        this.childrenCount = childrenCount;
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

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getBusiness() {
        return business;
    }

    public void setBusiness(String business) {
        this.business = business;
    }

    public Integer getIncome() {
        return income;
    }

    public void setIncome(Integer income) {
        this.income = income;
    }

    public Integer getConveyance() {
        return conveyance;
    }

    public void setConveyance(Integer conveyance) {
        this.conveyance = conveyance;
    }

    public String getWechat() {
        return wechat;
    }

    public void setWechat(String wechat) {
        this.wechat = wechat;
    }

    public String getReference() {
        return reference;
    }

    public void setReference(String reference) {
        this.reference = reference;
    }

    public String getInviteCode() {
        return inviteCode;
    }

    public void setInviteCode(String inviteCode) {
        this.inviteCode = inviteCode;
    }

    public List<Integer> getHobbyList() {
        return hobbyList;
    }

    public void setHobbyList(List<Integer> hobbyList) {
        this.hobbyList = hobbyList;
    }

    public String getThirdCardNo() {
        return thirdCardNo;
    }

    public void setThirdCardNo(String thirdCardNo) {
        this.thirdCardNo = thirdCardNo;
    }

    public Integer getIsPostal() {
        return isPostal;
    }

    public void setIsPostal(Integer isPostal) {
        this.isPostal = isPostal;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }

    public Integer getCredentialsType() {
        return credentialsType;
    }

    public void setCredentialsType(Integer credentialsType) {
        this.credentialsType = credentialsType;
    }

    public String getCredentials() {
        return credentials;
    }

    public void setCredentials(String credentials) {
        this.credentials = credentials;
    }

    public LocalDate getChildBirthday1() {
        return childBirthday1;
    }

    public void setChildBirthday1(LocalDate childBirthday1) {
        this.childBirthday1 = childBirthday1;
    }

    public LocalDate getChildBirthday2() {
        return childBirthday2;
    }

    public void setChildBirthday2(LocalDate childBirthday2) {
        this.childBirthday2 = childBirthday2;
    }

    public LocalDate getChildBirthday3() {
        return childBirthday3;
    }

    public void setChildBirthday3(LocalDate childBirthday3) {
        this.childBirthday3 = childBirthday3;
    }

    public List<Integer> getFocusInfoList() {
        return focusInfoList;
    }

    public void setFocusInfoList(List<Integer> focusInfoList) {
        this.focusInfoList = focusInfoList;
    }

    public List<Integer> getAcceptInfoTypeList() {
        return acceptInfoTypeList;
    }

    public void setAcceptInfoTypeList(List<Integer> acceptInfoTypeList) {
        this.acceptInfoTypeList = acceptInfoTypeList;
    }

    public List<Integer> getShoppingInterestList() {
        return shoppingInterestList;
    }

    public void setShoppingInterestList(List<Integer> shoppingInterestList) {
        this.shoppingInterestList = shoppingInterestList;
    }

    public List<Integer> getActiveInterestList() {
        return activeInterestList;
    }

    public void setActiveInterestList(List<Integer> activeInterestList) {
        this.activeInterestList = activeInterestList;
    }
}
