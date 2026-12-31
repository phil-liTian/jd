package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;


public class GetUserEnergyListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户ID、手机号")
    private String userMobile;

    @ApiModelProperty(value = "兑换类型：0,全部; 1,兑换树苗; 3,兑换积分; 13,兑换树苗或积分; 14,兑换树苗和积分")
    private Integer exchangeType;

    @ApiModelProperty(value = "累计绿能")
    private Integer totalEnergyStart;
    private Integer totalEnergyEnd;

    @ApiModelProperty(value = "剩余绿能")
    private Integer remainingEnergyStart;
    private Integer remainingEnergyEnd;

    @ApiModelProperty(value = "碳值：1：有；2：无")
    private Integer carbonType;

    @ApiModelProperty(value = "开始时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    @ApiModelProperty(value = "结束时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public Integer getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(Integer exchangeType) {
        this.exchangeType = exchangeType;
    }

    public Integer getTotalEnergyStart() {
        return totalEnergyStart;
    }

    public void setTotalEnergyStart(Integer totalEnergyStart) {
        this.totalEnergyStart = totalEnergyStart;
    }

    public Integer getTotalEnergyEnd() {
        return totalEnergyEnd;
    }

    public void setTotalEnergyEnd(Integer totalEnergyEnd) {
        this.totalEnergyEnd = totalEnergyEnd;
    }

    public Integer getRemainingEnergyStart() {
        return remainingEnergyStart;
    }

    public void setRemainingEnergyStart(Integer remainingEnergyStart) {
        this.remainingEnergyStart = remainingEnergyStart;
    }

    public Integer getRemainingEnergyEnd() {
        return remainingEnergyEnd;
    }

    public void setRemainingEnergyEnd(Integer remainingEnergyEnd) {
        this.remainingEnergyEnd = remainingEnergyEnd;
    }

    public Integer getCarbonType() {
        return carbonType;
    }

    public void setCarbonType(Integer carbonType) {
        this.carbonType = carbonType;
    }

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }
}
