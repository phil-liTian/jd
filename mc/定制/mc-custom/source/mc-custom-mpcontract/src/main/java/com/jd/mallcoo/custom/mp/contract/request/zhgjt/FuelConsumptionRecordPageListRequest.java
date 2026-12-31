package com.jd.mallcoo.custom.mp.contract.request.zhgjt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 消费记录分页查询请求
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
public class FuelConsumptionRecordPageListRequest extends BasePageRequest {
    /**
     * 加油站站点
     */
    @JsonProperty("GasStation")
    private String gasStation;
    
    /**
     * 油品
     */
    @JsonProperty("OilType")
    private String oilType;
    
    /**
     * 手机号
     */
    @JsonProperty("UserMobile")
    private String userMobile;
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="TimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeStart")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="TimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeEnd")
    private LocalDateTime timeEnd;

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

    public String getGasStation() {
        return gasStation;
    }

    public void setGasStation(String gasStation) {
        this.gasStation = gasStation;
    }

    public String getOilType() {
        return oilType;
    }

    public void setOilType(String oilType) {
        this.oilType = oilType;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }
}