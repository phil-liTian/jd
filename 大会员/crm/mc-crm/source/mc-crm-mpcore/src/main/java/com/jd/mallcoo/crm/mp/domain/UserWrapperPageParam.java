package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.framework.validators.annotation.InList;
import org.apache.commons.lang3.StringUtils;

import javax.validation.constraints.Min;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
public class UserWrapperPageParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 手机号码
     */
    private String mobile;
    /**
     * 状态
     */
    private Integer bizStatus;
    /**
     * 黑名单或白名单
     */
    private Integer blackOrWhite;

    //region 高级搜索参数

    /**
     * 用户id
     */
    private Long id;
    /**
     * 注册时间开始
     */
    private LocalDateTime createTimeStart;
    /**
     * 注册时间截止
     */
    private LocalDateTime createTimeEnd;
    /**
     * 注册来源项目id
     */
    private Long registedProjectId;
    /**
     * 激活项目id
     */
    private Long activatedProjectId;
    /**
     * 注册来源
     */
    private Integer dataSource;
    /**
     * 注册系统
     */
    private Integer originSystem;
    /**
     * 姓名
     */
    private String userName;
    /**
     * 性别
     */
    private Integer gender;
    /**
     * 开始年龄
     */
    private Integer ageStart;
    /**
     * 截止年龄
     */
    private Integer ageEnd;
    /**
     * 起始出生年份
     */
    private Integer birthYearStart;
    /**
     * 截止出生年份
     */
    private Integer birthYearEnd;
    /**
     * 起始出生月
     */
    private Integer birthMonthStart;
    /**
     * 截止出生月
     */
    private Integer birthMonthEnd;
    /**
     * 起始出生日
     */
    private Integer birthDayStart;
    /**
     * 截止出生日
     */
    private Integer birthDayEnd;
    /**
     * 证件类型
     */
    @InList(value = {0, 1, 2, 3, 4, 5, 6})
    private Integer credentialsType;
    /**
     * 证件号码
     */
    private String credentials;
    /**
     * 学历
     */
    @InList(value = {0, 1, 2, 3, 4, 5, 6, 7})
    private Integer education;
    /**
     * 婚姻状况
     */
    @InList(value = {0, 1, 2, 3})
    private Integer marital;
    /**
     * 是否有子女
     */
    @InList(value = {0, 1, 2, 3})
    private Integer hasChildren;
    /**
     * 省ID
     */
    @Min(0)
    private Long provinceId;
    /**
     * 市ID
     */
    @Min(0)
    private Long cityId;
    /**
     * 区ID
     */
    @Min(0)
    private Long distrcitsId;
    /**
     * 职业
     */
    private String business;
    /**
     * 起始子女出生月
     */
    private Integer childBirthMonthStart;
    /**
     * 截止子女出生月
     */
    private Integer childBirthMonthEnd;
    /**
     * 起始子女出生日
     */
    private Integer childBirthDayStart;
    /**
     * 截止子女出生日
     */
    private Integer childBirthDayEnd;
    /**
     * 起始最近修改时间
     */
    private LocalDateTime updateTimeStart;
    /**
     * 截止最近修改时间
     */
    private LocalDateTime updateTimeEnd;

    //endregion

    private boolean baseQuery;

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

    public boolean isBaseQuery() {
        return createTimeStart == null && createTimeEnd == null &&
                activatedProjectId == null && dataSource == null && originSystem == null &&
                StringUtils.isBlank(userName) && gender == null && ageStart == null &&
                ageEnd == null && birthYearStart == null && birthYearEnd == null &&
                birthMonthStart == null && birthMonthEnd == null && birthDayStart == null;
    }
}
