package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.io.Serializable;
import java.time.LocalDateTime;


public class QryMonthCarInfoPageReq extends BasePageRequest implements Serializable {

    @ApiModelProperty(value = "车牌号")
    private String carNum;

    @ApiModelProperty(value = "绑定用户")
    private Long bindUser;

    @ApiModelProperty(value = "手机号")
    private String phone;

    @ApiModelProperty(value = "姓名")
    private String userName;

    @ApiModelProperty(value = "公司")
    private String company;

    @ApiModelProperty(value = "关联时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String relationTimeStart;

    @ApiModelProperty(value = "关联时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String relationTimeEnd;

    @ApiModelProperty(value = "来源订单")
    private String orderNum;

    @ApiModelProperty(value = "生效时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String effectTimeStart;

    @ApiModelProperty(value = "生效时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String effectTimeEnd;

    @ApiModelProperty(value = "失效时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String invalidTimeStart;

    @ApiModelProperty(value = "失效时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String invalidTimeEnd;

    private Integer userType;
    private Integer RightsStatus;
    private Integer buildId;

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public Integer getRightsStatus() {
        return RightsStatus;
    }

    public void setRightsStatus(Integer rightsStatus) {
        RightsStatus = rightsStatus;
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

    public String getRelationTimeStart() {
        return relationTimeStart;
    }

    public void setRelationTimeStart(String relationTimeStart) {
        this.relationTimeStart = relationTimeStart;
    }

    public String getRelationTimeEnd() {
        return relationTimeEnd;
    }

    public void setRelationTimeEnd(String relationTimeEnd) {
        this.relationTimeEnd = relationTimeEnd;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public String getEffectTimeStart() {
        return effectTimeStart;
    }

    public void setEffectTimeStart(String effectTimeStart) {
        this.effectTimeStart = effectTimeStart;
    }

    public String getEffectTimeEnd() {
        return effectTimeEnd;
    }

    public void setEffectTimeEnd(String effectTimeEnd) {
        this.effectTimeEnd = effectTimeEnd;
    }

    public String getInvalidTimeStart() {
        return invalidTimeStart;
    }

    public void setInvalidTimeStart(String invalidTimeStart) {
        this.invalidTimeStart = invalidTimeStart;
    }

    public String getInvalidTimeEnd() {
        return invalidTimeEnd;
    }

    public void setInvalidTimeEnd(String invalidTimeEnd) {
        this.invalidTimeEnd = invalidTimeEnd;
    }
}
