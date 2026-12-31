package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;


public class QryMonthCarUserPageRes extends BaseDto {



    @ApiModelProperty(value = "用户id")
    @ExcelAttribute(order = 1, headerName = "用户id")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order = 4, headerName = "手机号")
    private String phone;

    @ApiModelProperty(value = "姓名")
    private String name;

    @ApiModelProperty(value = "公司")
    @ExcelAttribute(order = 5, headerName = "公司")
    private String company;

    @ApiModelProperty(value = "月租车类型")
    private Long userType;

    @ApiModelProperty(value = "月租车类型字符串")
    @ExcelAttribute(order = 6, headerName = "月租类型")
    private String userTypeStr;

    @ApiModelProperty(value = "认证时间")
    @ExcelAttribute(order = 8, headerName = "认证时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime authTime;

    @ApiModelProperty(value = "认证时间字符串")
    private String authTimeStr;

    @ApiModelProperty(value = "用户状态")
    private Integer userStatus;

    @ApiModelProperty(value = "用户状态字符串")
    @ExcelAttribute(order = 9, headerName = "用户状态")
    private String userStatusStr;

    @ApiModelProperty(value = "车牌号1")
    @ExcelAttribute(order = 10, headerName = "车牌号1")
    private String carNumOne;

    @ApiModelProperty(value = "车牌号2")
    @ExcelAttribute(order = 11, headerName = "车牌号2")
    private String carNumTwo;

    @ApiModelProperty(value = "车牌号数组")
    private List<CarNumsRes> carNums;



    /**
     * 停简单购买用户id
     */
    @ExcelAttribute(order = 2, headerName = "购买用户id")
    private String tJD_userinfoId;

    /**
     * 停简单长租卡id
     */
    @ExcelAttribute(order = 3, headerName = "长租卡id")
    private String tJD_cardId;

    private List<SyncUserLog> logs;
    @ExcelAttribute(order = 7, headerName = "楼栋")
    private String buildName;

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

    public List<SyncUserLog> getLogs() {
        return logs;
    }

    public void setLogs(List<SyncUserLog> logs) {
        this.logs = logs;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public String getAuthTimeStr() {
        return authTimeStr;
    }

    public void setAuthTimeStr(String authTimeStr) {
        this.authTimeStr = authTimeStr;
    }

    public List<CarNumsRes> getCarNums() {
        return carNums;
    }

    public void setCarNums(List<CarNumsRes> carNums) {
        this.carNums = carNums;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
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

    public String getUserTypeStr() {
        return userTypeStr;
    }

    public void setUserTypeStr(String userTypeStr) {
        this.userTypeStr = userTypeStr;
    }

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public Integer getUserStatus() {
        return userStatus;
    }

    public void setUserStatus(Integer userStatus) {
        this.userStatus = userStatus;
    }

    public String getUserStatusStr() {
        return userStatusStr;
    }

    public void setUserStatusStr(String userStatusStr) {
        this.userStatusStr = userStatusStr;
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
}
