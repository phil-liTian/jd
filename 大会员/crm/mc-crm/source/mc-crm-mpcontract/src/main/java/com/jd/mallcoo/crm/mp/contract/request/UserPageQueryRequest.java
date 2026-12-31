package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 用户分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
@ApiModel(value = "用户分页查询参数")
public class UserPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 状态
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "状态")
    private Integer bizStatus;
    /**
     * 黑名单或白名单
     */
    @ApiModelProperty(value = "黑名单或白名单")
    private Integer blackOrWhite;

    //region 高级搜索参数

    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long id;
    /**
     * 注册时间开始
     */
    @ApiModelProperty(value = "注册时间开始")
    private LocalDateTime createTimeStart;
    /**
     * 注册时间截止
     */
    @ApiModelProperty(value = "注册时间截止")
    private LocalDateTime createTimeEnd;
    /**
     * 注册来源项目id
     */
    @ApiModelProperty(value = "注册来源项目id")
    private Long registedProjectId;
    /**
     * 激活项目id
     */
    @ApiModelProperty(value = "激活项目id")
    private Long activatedProjectId;
    /**
     * 注册来源
     */
    @InList(value = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22})
    @ApiModelProperty(value = "注册来源。1-安卓, 2-苹果, 3-网站, 4-商家设备, 5-微信接口, 6-Portal, 7-支付宝APP, 8-车场成万定制, 9-平安付, 10-新美大, " +
            "11-微信小程序, 12-微信会员卡, 13-美味, 14-及刻快应用, 15-淘宝, 16-招商银行, 17-管理后台, 18-POS, 19-智慧大屏,20-智慧大屏至移动端," +
            "21-支付宝小程序,22-云闪付",
            allowableValues = "1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22")
    private Integer dataSource;
    /**
     * 注册系统
     */
    @InList(value = {1, 2, 3, 4})
    @ApiModelProperty(value = "注册系统。1-猫酷应用, 2-支付宝APP, 3-平安付, 4-新美大", allowableValues = "1,2,3,4")
    private Integer originSystem;
    /**
     * 姓名
     */
    @Length(max = 20)
    @ApiModelProperty(value = "姓名，不超过20个字符")
    private String userName;
    /**
     * 性别
     */
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "性别。0-未知, 1-男, 2-女", allowableValues = "0,1,2")
    private Integer gender;
    /**
     * 开始年龄
     */
    @Range(min = 0, max = 120)
    @ApiModelProperty(value = "开始年龄，取值范围：0到120")
    private Integer ageStart;
    /**
     * 截止年龄
     */
    @Range(min = 0, max = 120)
    @ApiModelProperty(value = "截止年龄，取值范围：0到120")
    private Integer ageEnd;
    /**
     * 起始出生年份
     */
    @ApiModelProperty(value = "起始出生年份")
    private Integer birthYearStart;
    /**
     * 截止出生年份
     */
    @ApiModelProperty(value = "截止出生年份")
    private Integer birthYearEnd;
    /**
     * 起始出生月
     */
    @ApiModelProperty(value = "起始出生月")
    private Integer birthMonthStart;
    /**
     * 截止出生月
     */
    @ApiModelProperty(value = "截止出生月")
    private Integer birthMonthEnd;
    /**
     * 起始出生日
     */
    @ApiModelProperty(value = "起始出生日")
    private Integer birthDayStart;
    /**
     * 截止出生日
     */
    @ApiModelProperty(value = "截止出生日")
    private Integer birthDayEnd;
    /**
     * 证件类型
     */
    @InList(value = {0, 1, 2, 3, 4, 5, 6})
    @ApiModelProperty(value = "证件类型，取值：0-未配置,1-身份证,2-军官证,3-护照,4-港澳居民通行证,5-台湾居民通行证,6-其他", allowableValues = "0,1,2,3,4,5,6")
    private Integer credentialsType;
    /**
     * 证件号码
     */
    @ApiModelProperty(value = "证件号码")
    private String credentials;
    /**
     * 学历
     */
    @InList(value = {0, 1, 2, 3, 4, 5, 6, 7})
    @ApiModelProperty(value = "学历，取值：0-未配置,1-初中,2-高中,3-专科,4-本科,5-研究生,6-博士,7-保密", allowableValues = "0,1,2,3,4,5,6,7")
    private Integer education;
    /**
     * 婚姻状况
     */
    @InList(value = {0, 1, 2, 3})
    @ApiModelProperty(value = "婚姻状况，取值：0-未配置,1-未婚,2-已婚,3-保密", allowableValues = "0,1,2,3")
    private Integer marital;
    /**
     * 是否有子女
     */
    @InList(value = {0, 1, 2, 3})
    @ApiModelProperty(value = "是否有子女，取值：0-未配置,1-是,2-否,3-保密", allowableValues = "0,1,2,3")
    private Integer hasChildren;
    /**
     * 省ID
     */
    @Min(0)
    @ApiModelProperty(value = "省ID")
    private Long provinceId;
    /**
     * 市ID
     */
    @Min(0)
    @ApiModelProperty(value = "市ID")
    private Long cityId;
    /**
     * 区ID
     */
    @Min(0)
    @ApiModelProperty(value = "区ID")
    private Long distrcitsId;
    /**
     * 职业
     */
    @ApiModelProperty(value = "职业")
    private String business;
    /**
     * 起始子女出生月
     */
    @ApiModelProperty(value = "起始子女出生月")
    private Integer childBirthMonthStart;
    /**
     * 截止子女出生月
     */
    @ApiModelProperty(value = "截止子女出生月")
    private Integer childBirthMonthEnd;
    /**
     * 起始子女出生日
     */
    @ApiModelProperty(value = "起始子女出生日")
    private Integer childBirthDayStart;
    /**
     * 截止子女出生日
     */
    @ApiModelProperty(value = "截止子女出生日")
    private Integer childBirthDayEnd;
    /**
     * 起始最近修改时间
     */
    @ApiModelProperty(value = "起始最近修改时间")
    private LocalDateTime updateTimeStart;
    /**
     * 截止最近修改时间
     */
    @ApiModelProperty(value = "截止最近修改时间")
    private LocalDateTime updateTimeEnd;

    //endregion


    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getBlackOrWhite() {
        return blackOrWhite;
    }

    public void setBlackOrWhite(Integer blackOrWhite) {
        this.blackOrWhite = blackOrWhite;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Long getRegistedProjectId() {
        return registedProjectId;
    }

    public void setRegistedProjectId(Long registedProjectId) {
        this.registedProjectId = registedProjectId;
    }

    public Long getActivatedProjectId() {
        return activatedProjectId;
    }

    public void setActivatedProjectId(Long activatedProjectId) {
        this.activatedProjectId = activatedProjectId;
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

    public Integer getAgeStart() {
        return ageStart;
    }

    public void setAgeStart(Integer ageStart) {
        this.ageStart = ageStart;
    }

    public Integer getAgeEnd() {
        return ageEnd;
    }

    public void setAgeEnd(Integer ageEnd) {
        this.ageEnd = ageEnd;
    }

    public Integer getBirthYearStart() {
        return birthYearStart;
    }

    public void setBirthYearStart(Integer birthYearStart) {
        this.birthYearStart = birthYearStart;
    }

    public Integer getBirthYearEnd() {
        return birthYearEnd;
    }

    public void setBirthYearEnd(Integer birthYearEnd) {
        this.birthYearEnd = birthYearEnd;
    }

    public Integer getBirthMonthStart() {
        return birthMonthStart;
    }

    public void setBirthMonthStart(Integer birthMonthStart) {
        this.birthMonthStart = birthMonthStart;
    }

    public Integer getBirthMonthEnd() {
        return birthMonthEnd;
    }

    public void setBirthMonthEnd(Integer birthMonthEnd) {
        this.birthMonthEnd = birthMonthEnd;
    }

    public Integer getBirthDayStart() {
        return birthDayStart;
    }

    public void setBirthDayStart(Integer birthDayStart) {
        this.birthDayStart = birthDayStart;
    }

    public Integer getBirthDayEnd() {
        return birthDayEnd;
    }

    public void setBirthDayEnd(Integer birthDayEnd) {
        this.birthDayEnd = birthDayEnd;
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

    public Long getProvinceId() {
        return provinceId;
    }

    public void setProvinceId(Long provinceId) {
        this.provinceId = provinceId;
    }

    public Long getCityId() {
        return cityId;
    }

    public void setCityId(Long cityId) {
        this.cityId = cityId;
    }

    public Long getDistrcitsId() {
        return distrcitsId;
    }

    public void setDistrcitsId(Long distrcitsId) {
        this.distrcitsId = distrcitsId;
    }

    public String getBusiness() {
        return business;
    }

    public void setBusiness(String business) {
        this.business = business;
    }

    public Integer getChildBirthMonthStart() {
        return childBirthMonthStart;
    }

    public void setChildBirthMonthStart(Integer childBirthMonthStart) {
        this.childBirthMonthStart = childBirthMonthStart;
    }

    public Integer getChildBirthMonthEnd() {
        return childBirthMonthEnd;
    }

    public void setChildBirthMonthEnd(Integer childBirthMonthEnd) {
        this.childBirthMonthEnd = childBirthMonthEnd;
    }

    public Integer getChildBirthDayStart() {
        return childBirthDayStart;
    }

    public void setChildBirthDayStart(Integer childBirthDayStart) {
        this.childBirthDayStart = childBirthDayStart;
    }

    public Integer getChildBirthDayEnd() {
        return childBirthDayEnd;
    }

    public void setChildBirthDayEnd(Integer childBirthDayEnd) {
        this.childBirthDayEnd = childBirthDayEnd;
    }

    public LocalDateTime getUpdateTimeStart() {
        return updateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        this.updateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return updateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        this.updateTimeEnd = updateTimeEnd;
    }
}
