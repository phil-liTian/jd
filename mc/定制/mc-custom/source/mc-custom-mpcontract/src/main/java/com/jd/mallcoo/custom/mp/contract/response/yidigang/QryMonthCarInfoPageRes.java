package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

public class QryMonthCarInfoPageRes extends BaseDto {

    @ApiModelProperty(value = "车牌号")
    @ExcelAttribute(order = 1, headerName = "车牌号")
    private String carNum;

    @ApiModelProperty(value = "绑定用户")
    @ExcelAttribute(order = 2, headerName = "绑定用户")
    private Long bindUser;

    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order = 3, headerName = "会员手机号")
    private String phone;

    @ApiModelProperty(value = "姓名")
    // @ExcelAttribute(order = 4, headerName = "姓名")
    private String userName;

    @ApiModelProperty(value = "公司")
    @ExcelAttribute(order = 5, headerName = "公司")
    private String company;

    @ApiModelProperty(value = "关联时间")
    private LocalDateTime relationTime;

    @ApiModelProperty(value = "关联时间字符串")
    @ExcelAttribute(order = 6, headerName = "关联时间")
    private String relationTimeStr;

    @ApiModelProperty(value = "来源订单")
    @ExcelAttribute(order = 7, headerName = "来源订单")
    private String orderNum;

    @ApiModelProperty(value = "生效时间")
    private LocalDateTime effectTime;

    @ApiModelProperty(value = "生效时间字符串")
    @ExcelAttribute(order = 8, headerName = "生效时间")
    private String effectTimeStr;

    @ApiModelProperty(value = "失效时间")
    private LocalDateTime invalidTime;

    @ApiModelProperty(value = "失效时间字符串")
    @ExcelAttribute(order = 9, headerName = "失效时间")
    private String invalidTimeStr;

    @ApiModelProperty(value = "权益状态")
    @ExcelAttribute(order = 10, headerName = "权益状态")
    private String RightsStatusStr;
    /**
     * 停简单车辆信息ID
     */
    @ExcelAttribute(order = 11, headerName = "停简单车辆信息ID")
    private  String TJD_carinfoId;

    /**
     * 月租车类型 枚举：CarUserEnum
     */
    private Integer userType;

    @ExcelAttribute(order = 12, headerName = "月租车类型")
    private String userTypeStr;

    @ExcelAttribute(order = 13, headerName = "楼栋")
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

    public String getUserTypeStr() {
        return userTypeStr;
    }

    public void setUserTypeStr(String userTypeStr) {
        this.userTypeStr = userTypeStr;
    }

    public String getTJD_carinfoId() {
        return TJD_carinfoId;
    }

    public void setTJD_carinfoId(String TJD_carinfoId) {
        this.TJD_carinfoId = TJD_carinfoId;
    }

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public String getRelationTimeStr() {
        return relationTimeStr;
    }

    public void setRelationTimeStr(String relationTimeStr) {
        this.relationTimeStr = relationTimeStr;
    }

    public String getEffectTimeStr() {
        return effectTimeStr;
    }

    public void setEffectTimeStr(String effectTimeStr) {
        this.effectTimeStr = effectTimeStr;
    }

    public String getInvalidTimeStr() {
        return invalidTimeStr;
    }

    public void setInvalidTimeStr(String invalidTimeStr) {
        this.invalidTimeStr = invalidTimeStr;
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

    public String getRightsStatusStr() {
        return RightsStatusStr;
    }

    public void setRightsStatusStr(String rightsStatusStr) {
        RightsStatusStr = rightsStatusStr;
    }

}
