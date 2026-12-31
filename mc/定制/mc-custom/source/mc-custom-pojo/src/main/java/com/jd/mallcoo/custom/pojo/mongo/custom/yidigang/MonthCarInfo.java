package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;


import java.time.LocalDateTime;

/**
 * 月租车信息
 */

@Document(collection = "MonthCarInfo")
public class MonthCarInfo extends BaseMallIdEntity {
    /**
     * 车牌号
     */
    @Field(value = "CarNum")
    private String carNum;

    /**
     * 绑定用户
     */
    @Field(value = "BindUser")
    private Long bindUser;

    /**
     * 手机号
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 姓名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 公司
     */
    @Field(value = "Company")
    private String company;

    /**
     * 关联时间
     */
    @Field(value = "RelationTime")
    private LocalDateTime relationTime;

    /**
     * 来源订单
     */
    @Field(value = "OrderNum")
    private String orderNum;

    /**
     * 生效时间
     */
    @Field(value = "EffectTime")
    private LocalDateTime effectTime;

    /**
     * 失效时间
     */
    @Field(value = "InvalidTime")
    private LocalDateTime invalidTime;

    /**
     * 权益状态 枚举：RightsStatusEnum
     */
    @Field(value = "RightsStatus")
    private Integer rightsStatus;

    /**
     * 停简单车辆信息ID
     */
    @Field(value = "TJD_CarinfoId")
    private  String TJD_carinfoId;

    /**
     * 月租车类型 枚举：CarUserEnum
     */
    @Field(value = "UserType")
    private Long userType;
    @Field(value = "BuildName")
    private String buildName;

    @Field(value = "BuildId")
    private Integer buildId;

    public String getBuildName() {
        return buildName;
    }

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public Long getUserType() {
        return userType;
    }

    public void setUserType(Long userType) {
        this.userType = userType;
    }

    public String getTJD_carinfoId() {
        return TJD_carinfoId;
    }

    public void setTJD_carinfoId(String TJD_carinfoId) {
        this.TJD_carinfoId = TJD_carinfoId;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Long getBindUser() {
        return bindUser;
    }

    public void setBindUser(Long bindUser) {
        this.bindUser = bindUser;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public LocalDateTime getRelationTime() {
        return relationTime;
    }

    public void setRelationTime(LocalDateTime relationTime) {
        this.relationTime = relationTime;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public LocalDateTime getEffectTime() {
        return effectTime;
    }

    public void setEffectTime(LocalDateTime effectTime) {
        this.effectTime = effectTime;
    }

    public LocalDateTime getInvalidTime() {
        return invalidTime;
    }

    public void setInvalidTime(LocalDateTime invalidTime) {
        this.invalidTime = invalidTime;
    }

    public Integer getRightsStatus() {
        return rightsStatus;
    }

    public void setRightsStatus(Integer rightsStatus) {
        this.rightsStatus = rightsStatus;
    }

}
