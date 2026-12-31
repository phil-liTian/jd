package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;


import java.time.LocalDateTime;
import java.util.List;

/**
 * 月租车用户
 */

@Document(collection = "MonthCarUser")
public class MonthCarUser extends BaseMallIdEntity {

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 手机号
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 姓名
     */
    @Field(value = "Name")
    private String name;

    /**
     * 公司
     */
    @Field(value = "Company")
    private String company;

    /**
     * 月租车类型 枚举：CarUserEnum
     */
    @Field(value = "UserType")
    private Long userType;

    /**
     * 认证时间
     */
    @Field(value = "AuthTime")
    private LocalDateTime authTime;

    /**
     * 用户状态 枚举：UserStatusEnum
     * 1：正常
     * 2：冻结
     */
    @Field(value = "UserStatus")
    private Integer userStatus;

    /**
     * 车牌号1
     */
    @Field(value = "CarNumOne")
    private String carNumOne;

    /**
     * 车牌号2
     */
    @Field(value = "CarNumTwo")
    private String carNumTwo;
    /**
     * 停简单购买用户id
     */
    @Field(value = "TJD_UserinfoId")
    private String tJD_userinfoId;

    /**
     * 停简单长租卡id
     */
    @Field(value = "TJD_CardId")
    private String tJD_cardId;

    @Field(value = "UsergroupId")
    private String usergroupId;

    /**
     * 协议管理
     */
    @Field(value = "AgreementManager")
    private String agreementManager;
    @Field(value = "BuildName")
    private String buildName;

    @Field(value = "BuildId")
    private Integer buildId;

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public String getBuildName() {
        return buildName;
    }

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public String getAgreementManager() {
        return agreementManager;
    }

    public void setAgreementManager(String agreementManager) {
        this.agreementManager = agreementManager;
    }

    public String getUsergroupId() {
        return usergroupId;
    }

    public void setUsergroupId(String usergroupId) {
        this.usergroupId = usergroupId;
    }

    private List<SyncUserLog> logs;

    public List<SyncUserLog> getLogs() {
        return logs;
    }

    public void setLogs(List<SyncUserLog> logs) {
        this.logs = logs;
    }

    public String gettJD_userinfoId() {
        return tJD_userinfoId;
    }

    public void settJD_userinfoId(String tJD_userinfoId) {
        this.tJD_userinfoId = tJD_userinfoId;
    }


    public String gettJD_cardId() {
        return tJD_cardId;
    }

    public void settJD_cardId(String tJD_cardId) {
        this.tJD_cardId = tJD_cardId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public Long getUserType() {
        return userType;
    }

    public void setUserType(Long userType) {
        this.userType = userType;
    }

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public Integer getUserStatus() {
        return userStatus;
    }

    public void setUserStatus(Integer userStatus) {
        this.userStatus = userStatus;
    }

    public String getCarNumOne() {
        return carNumOne;
    }

    public void setCarNumOne(String carNumOne) {
        this.carNumOne = carNumOne;
    }

    public String getCarNumTwo() {
        return carNumTwo;
    }

    public void setCarNumTwo(String carNumTwo) {
        this.carNumTwo = carNumTwo;
    }



}
