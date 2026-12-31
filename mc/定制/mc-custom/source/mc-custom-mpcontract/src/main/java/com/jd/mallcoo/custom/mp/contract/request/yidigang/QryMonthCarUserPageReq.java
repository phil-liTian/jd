package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

public class QryMonthCarUserPageReq extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    private String phone;

    @ApiModelProperty(value = "姓名")
    private String name;

    @ApiModelProperty(value = "公司")
    private String company;

    @ApiModelProperty(value = "月租车类型")
    private Integer userType;

    @ApiModelProperty(value = "认证时间 开始")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String authTimeStart;

    @ApiModelProperty(value = "认证时间 结束")
//    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String authTimeEnd;

    @ApiModelProperty(value = "用户状态")
    private Integer userStatus;

    @ApiModelProperty(value = "车牌号")
    private String carNum;

    private Long buildId;

    public Long getBuildId() {
        return buildId;
    }

    public void setBuildId(Long buildId) {
        this.buildId = buildId;
    }

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        return null;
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

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public String getAuthTimeStart() {
        return authTimeStart;
    }

    public void setAuthTimeStart(String authTimeStart) {
        this.authTimeStart = authTimeStart;
    }

    public String getAuthTimeEnd() {
        return authTimeEnd;
    }

    public void setAuthTimeEnd(String authTimeEnd) {
        this.authTimeEnd = authTimeEnd;
    }

    public Integer getUserStatus() {
        return userStatus;
    }

    public void setUserStatus(Integer userStatus) {
        this.userStatus = userStatus;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    
}
