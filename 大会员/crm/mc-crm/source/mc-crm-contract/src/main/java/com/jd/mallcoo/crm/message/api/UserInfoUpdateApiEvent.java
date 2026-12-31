package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.converter.*;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDate;
import java.util.List;

/**
 * 用户资料更新 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserInfoUpdateApiEvent extends BaseApiMsg {
    /**
     * 用户id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @UrlEncode
    private String userName;

    /**
     * 性别 0:未配置|1:男|2:女|
     */
    @JsonProperty("Gender")
    private Integer gender;

    /**
     * 年龄
     */
    @JsonProperty("Age")
    private Integer age;

    /**
     * 生日
     */
    @JsonProperty("Birthday")
    private LocalDate birthday;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    private String email;

    /**
     * 学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密|
     */
    @JsonProperty("Education")
    @EnumValueConvert
    private Integer education;

    /**
     * 婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|
     */
    @JsonProperty("Marital")
    @EnumValueConvert
    private Integer marital;

    /**
     * 是否有子女 0:未配置|1:是|2:否|3:保密|
     */
    @JsonProperty("HasChildren")
    @EnumValueConvert(HasChildrenEnumValueConverter.class)
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @JsonProperty("ChildrenCount")
    private Integer childrenCount;

    /**
     * 省市区{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
     */
    @JsonProperty("ProvincialAreas")
    @UrlEncode
    private String provincialAreas;

    /**
     * 省ID
     */
    @JsonIgnore
    private Long provinceId;

    /**
     * 省
     */
    @JsonIgnore
    private String province;

    /**
     * 市ID
     */
    @JsonIgnore
    private Long cityId;

    /**
     * 市
     */
    @JsonIgnore
    private String city;

    /**
     * 区ID
     */
    @JsonIgnore
    private Long districtsId;

    /**
     * 区
     */
    @JsonIgnore
    private String districts;

    /**
     * 详细地址
     */
    @JsonProperty("Address")
    @UrlEncode
    private String address;

    /**
     * 职业
     */
    @JsonProperty("Business")
    @UrlEncode
    private String business;

    /**
     * 收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密
     */
    @JsonProperty("Income")
    @EnumValueConvert
    private Integer income;

    /**
     * 交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|
     */
    @JsonProperty("Conveyance")
    @EnumValueConvert
    private Integer conveyance;

    /**
     * 微信号
     */
    @JsonProperty("Wechat")
    @UrlEncode
    private String wechat;

    /**
     * 推荐人
     */
    @JsonProperty("Reference")
    @UrlEncode
    private String reference;

    /**
     * 授权码
     */
    @JsonProperty("InviteCode")
    @UrlEncode
    private String inviteCode;

    /**
     * 业务爱好
     */
    @JsonProperty("HobbyList")
    @EnumValueConvert
    private List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    @JsonProperty("ThirdCardNo")
    @UrlEncode
    private String thirdCardNo;

    /**
     * 是否接受邮递 0:否|1:是
     */
    @JsonProperty("IsPostal")
    @EnumValueConvert(IsPostalEnumValueConverter.class)
    private Integer isPostal;

    /**
     * 车牌号
     */
    @JsonProperty("CarNo")
    @UrlEncode
    private String carNo;

    /**
     * 身份证号
     */
    @JsonProperty("IDNum")
    private String idNum;

    /**
     * 证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他
     */
    @JsonProperty("CredentialsType")
    private Integer credentialsType;

    /**
     * 证件号
     */
    @JsonProperty("Credentials")
    @UrlEncode
    private String credentials;

    /**
     * 子女生日1
     */
    @JsonProperty("ChildrenBirthday1")
    private LocalDate childBirthday1;

    /**
     * 子女生日2
     */
    @JsonProperty("ChildrenBirthday2")
    private LocalDate childBirthday2;

    /**
     * 子女生日3
     */
    @JsonProperty("ChildrenBirthday3")
    private LocalDate childBirthday3;

    /**
     * 关注信息
     */
    @JsonProperty("FocusInfoList")
    @EnumValueConvert
    private List<Integer> focusInfoList;

    /**
     * 接受信息方式
     */
    @JsonProperty("AcceptInfoTypeList")
    @EnumValueConvert
    private List<Integer> acceptInfoTypeList;

    /**
     * 购物喜好
     */
    @JsonProperty("ShoppingInterestList")
    @EnumValueConvert
    private List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     */
    @JsonProperty("ActiveInterestList")
    @EnumValueConvert
    private List<Integer> activeInterestList;

    /**
     * 备注1
     */
    @JsonProperty("Remark1")
    @UrlEncode
    private String remark1;

    /**
     * 备注2
     */
    @JsonProperty("Remark2")
    @UrlEncode
    private String remark2;

    /**
     * 备注3
     */
    @JsonProperty("Remark3")
    @UrlEncode
    private String remark3;

    /**
     * 备注4
     */
    @JsonProperty("Remark4")
    @UrlEncode
    private String remark4;

    /**
     * 备注5
     */
    @JsonProperty("Remark5")
    @UrlEncode
    private String remark5;

    /**
     * 备注6
     */
    @JsonProperty("Remark6")
    @UrlEncode
    private String remark6;

    /**
     * 备注7
     */
    @JsonProperty("Remark7")
    @UrlEncode
    private String remark7;

    /**
     * 备注8
     */
    @JsonProperty("Remark8")
    @UrlEncode
    private String remark8;

    /**
     * 备注9
     */
    @JsonProperty("Remark9")
    @UrlEncode
    private String remark9;

    /**
     * 备注10
     */
    @JsonProperty("Remark10")
    @UrlEncode
    private String remark10;

    /**
     * 备注11
     */
    @JsonProperty("Remark11")
    @UrlEncode
    private String remark11;

    /**
     * 备注12
     */
    @JsonProperty("Remark12")
    @UrlEncode
    private String remark12;

    /**
     * 备注13
     */
    @JsonProperty("Remark13")
    @UrlEncode
    private String remark13;

    /**
     * 备注14
     */
    @JsonProperty("Remark14")
    @UrlEncode
    private String remark14;

    /**
     * 备注15
     */
    @JsonProperty("Remark15")
    @UrlEncode
    private String remark15;

    /**
     * 备注16
     */
    @JsonProperty("Remark16")
    @UrlEncode
    private String remark16;

    /**
     * 备注17
     */
    @JsonProperty("Remark17")
    @UrlEncode
    private String remark17;

    /**
     * 备注18
     */
    @JsonProperty("Remark18")
    @UrlEncode
    private String remark18;

    /**
     * 备注19
     */
    @JsonProperty("Remark19")
    @UrlEncode
    private String remark19;

    /**
     * 备注20
     */
    @JsonProperty("Remark20")
    @UrlEncode
    private String remark20;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public String getProvincialAreas() {
        return provincialAreas;
    }

    public void setProvincialAreas(String provincialAreas) {
        this.provincialAreas = provincialAreas;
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

    public String getIdNum() {
        return idNum;
    }

    public void setIdNum(String idNum) {
        this.idNum = idNum;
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

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public String getRemark5() {
        return remark5;
    }

    public void setRemark5(String remark5) {
        this.remark5 = remark5;
    }

    public String getRemark6() {
        return remark6;
    }

    public void setRemark6(String remark6) {
        this.remark6 = remark6;
    }

    public String getRemark7() {
        return remark7;
    }

    public void setRemark7(String remark7) {
        this.remark7 = remark7;
    }

    public String getRemark8() {
        return remark8;
    }

    public void setRemark8(String remark8) {
        this.remark8 = remark8;
    }

    public String getRemark9() {
        return remark9;
    }

    public void setRemark9(String remark9) {
        this.remark9 = remark9;
    }

    public String getRemark10() {
        return remark10;
    }

    public void setRemark10(String remark10) {
        this.remark10 = remark10;
    }

    public String getRemark11() {
        return remark11;
    }

    public void setRemark11(String remark11) {
        this.remark11 = remark11;
    }

    public String getRemark12() {
        return remark12;
    }

    public void setRemark12(String remark12) {
        this.remark12 = remark12;
    }

    public String getRemark13() {
        return remark13;
    }

    public void setRemark13(String remark13) {
        this.remark13 = remark13;
    }

    public String getRemark14() {
        return remark14;
    }

    public void setRemark14(String remark14) {
        this.remark14 = remark14;
    }

    public String getRemark15() {
        return remark15;
    }

    public void setRemark15(String remark15) {
        this.remark15 = remark15;
    }

    public String getRemark16() {
        return remark16;
    }

    public void setRemark16(String remark16) {
        this.remark16 = remark16;
    }

    public String getRemark17() {
        return remark17;
    }

    public void setRemark17(String remark17) {
        this.remark17 = remark17;
    }

    public String getRemark18() {
        return remark18;
    }

    public void setRemark18(String remark18) {
        this.remark18 = remark18;
    }

    public String getRemark19() {
        return remark19;
    }

    public void setRemark19(String remark19) {
        this.remark19 = remark19;
    }

    public String getRemark20() {
        return remark20;
    }

    public void setRemark20(String remark20) {
        this.remark20 = remark20;
    }
}
