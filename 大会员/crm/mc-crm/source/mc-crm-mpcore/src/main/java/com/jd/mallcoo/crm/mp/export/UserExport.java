package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.*;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-17
 */
public class UserExport {
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    private Long id;
    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    private String mobile;
    /**
     * 注册时间
     */
    @ExcelProperty(value = "注册时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 状态
     */
    @ExcelProperty(value = "状态", converter = BizStatusConverter.class)
    private Integer bizStatus;
    /**
     * 激活项目
     */
    @ExcelProperty("激活项目")
    private String activeProjectNames;
    /**
     * 来源平台
     */
    @ExcelProperty(value = "来源平台", converter = DataSourceConverter.class)
    private Integer dataSource;
    /**
     * 来源系统
     */
    @ExcelProperty(value = "来源系统", converter = OriginSystemConverter.class)
    private Integer originSystem;
    /**
     * 最后更新时间
     */
    @ExcelProperty(value = "最后更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    /**
     * 姓名
     */
    @ExcelProperty("姓名")
    private String userName;

    /**
     * 性别 0:未配置|1:男|2:女|
     */
    @ExcelProperty(value = "性别", converter = GenderConverter.class)
    private Integer gender;

    /**
     * 年龄
     */
    @ExcelProperty("年龄")
    private Integer age;

    /**
     * 生日
     */
    @ExcelProperty(value = "生日", converter = LocalDateConverter.class)
    private LocalDate birthday;

    /**
     * 身份证号
     */
    @ExcelProperty("身份证号")
    private String idNum;

    /**
     * 邮箱
     */
    @ExcelProperty("邮箱")
    private String email;

    /**
     * 学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密|
     */
    @ExcelProperty(value = "学历", converter = EducationConverter.class)
    private Integer education;

    /**
     * 婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|
     */
    @ExcelProperty(value = "婚姻状况", converter = MaritalConverter.class)
    private Integer marital;

    /**
     * 是否有子女 0:未配置|1:是|2:否|3:保密|
     */
    @ExcelProperty(value = "是否有子女", converter = HasChildrenConverter.class)
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @ExcelProperty("子女个数")
    private Integer childrenCount;

    /**
     * 省
     */
    @ExcelProperty("省")
    private String province;

    /**
     * 市
     */
    @ExcelProperty("市")
    private String city;

    /**
     * 区
     */
    @ExcelProperty("区")
    private String districts;

    /**
     * 详细地址
     */
    @ExcelProperty("详细地址")
    private String address;

    /**
     * 职业
     */
    @ExcelProperty("职业")
    private String business;

    /**
     * 收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密
     */
    @ExcelProperty(value = "收入", converter = IncomeConverter.class)
    private Integer income;

    /**
     * 交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|
     */
    @ExcelProperty(value = "交通工具", converter = ConveyanceConverter.class)
    private Integer conveyance;

    /**
     * 微信号
     */
    @ExcelProperty("微信号")
    private String wechat;

    /**
     * 推荐人
     */
    @ExcelProperty("推荐人")
    private String reference;

    /**
     * 授权码
     */
    @ExcelProperty("授权码")
    private String inviteCode;

    /**
     * 业务爱好
     */
    @ExcelProperty(value = "业务爱好", converter = HobbyListConverter.class)
    private List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    @ExcelProperty("第三方卡号")
    private String thirdCardNo;

    /**
     * 是否接受邮递 0:否|1:是
     */
    @ExcelProperty(value = "是否接受邮递", converter = BooleanConverter.class)
    private Integer isPostal;

    /**
     * 车牌号
     */
    @ExcelProperty("车牌号")
    private String carNo;

    /**
     * 证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他
     */
    @ExcelProperty(value = "证件类型", converter = CredentialsTypeConverter.class)
    private Integer credentialsType;

    /**
     * 证件号
     */
    @ExcelProperty("证件号")
    private String credentials;

    /**
     * 子女生日1
     */
    @ExcelProperty(value = "子女生日1", converter = LocalDateConverter.class)
    private LocalDate childBirthday1;

    /**
     * 子女生日2
     */
    @ExcelProperty(value = "子女生日2", converter = LocalDateConverter.class)
    private LocalDate childBirthday2;

    /**
     * 子女生日3
     */
    @ExcelProperty(value = "子女生日3", converter = LocalDateConverter.class)
    private LocalDate childBirthday3;

    /**
     * 关注信息
     */
    @ExcelProperty(value = "关注信息", converter = FocusInfoListConverter.class)
    private List<Integer> focusInfoList;

    /**
     * 接受信息方式
     */
    @ExcelProperty(value = "接受信息方式", converter = AcceptInfoListConverter.class)
    private List<Integer> acceptInfoTypeList;

    /**
     * 购物喜好
     */
    @ExcelProperty(value = "购物喜好", converter = ShoppingInterestListConverter.class)
    private List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     */
    @ExcelProperty(value = "活动喜好", converter = ActiveInterestListConverter.class)
    private List<Integer> activeInterestList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getActiveProjectNames() {
        return activeProjectNames;
    }

    public void setActiveProjectNames(String activeProjectNames) {
        this.activeProjectNames = activeProjectNames;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public Integer getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Integer originSystem) {
        this.originSystem = originSystem;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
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
