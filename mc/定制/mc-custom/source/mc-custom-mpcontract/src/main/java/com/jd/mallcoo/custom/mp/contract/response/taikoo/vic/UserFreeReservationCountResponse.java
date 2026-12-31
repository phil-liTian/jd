package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.fasterxml.jackson.annotation.JsonIgnore;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 用户剩余免费预约次数响应
 */
@ApiModel("用户剩余免费预约次数响应")
public class UserFreeReservationCountResponse {

    @ApiModelProperty("用户ID")
    private Long userId;

    @ApiModelProperty("用户手机号")
    private String mobile;

    @ApiModelProperty("临时预约免费次数")
    private int temporaryReservationFreeCount = 0;

    @ApiModelProperty("提前预约免费次数")
    private int advanceReservationFreeCount = 0;

    @ApiModelProperty("免费下午茶次数")
    private int freeAfternoonTeaCount = 0;


    @JsonIgnore
    private int temporaryReservationRealFreeCount = 0;

    @JsonIgnore
    private int advanceReservationRealFreeCount = 0;

    @JsonIgnore
    private int freeAfternoonRealTeaCount = 0;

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


    public int getTemporaryReservationFreeCount() {
        return temporaryReservationFreeCount;
    }

    public void setTemporaryReservationFreeCount(int temporaryReservationFreeCount) {
        this.temporaryReservationFreeCount = temporaryReservationFreeCount;
    }

    public int getAdvanceReservationFreeCount() {
        return advanceReservationFreeCount;
    }

    public void setAdvanceReservationFreeCount(int advanceReservationFreeCount) {
        this.advanceReservationFreeCount = advanceReservationFreeCount;
    }

    public int getFreeAfternoonTeaCount() {
        return freeAfternoonTeaCount;
    }

    public void setFreeAfternoonTeaCount(int freeAfternoonTeaCount) {
        this.freeAfternoonTeaCount = freeAfternoonTeaCount;
    }

    public int getTemporaryReservationRealFreeCount() {
        return temporaryReservationRealFreeCount;
    }

    public void setTemporaryReservationRealFreeCount(int temporaryReservationRealFreeCount) {
        this.temporaryReservationRealFreeCount = temporaryReservationRealFreeCount;
    }

    public int getAdvanceReservationRealFreeCount() {
        return advanceReservationRealFreeCount;
    }

    public void setAdvanceReservationRealFreeCount(int advanceReservationRealFreeCount) {
        this.advanceReservationRealFreeCount = advanceReservationRealFreeCount;
    }

    public int getFreeAfternoonRealTeaCount() {
        return freeAfternoonRealTeaCount;
    }

    public void setFreeAfternoonRealTeaCount(int freeAfternoonRealTeaCount) {
        this.freeAfternoonRealTeaCount = freeAfternoonRealTeaCount;
    }
}