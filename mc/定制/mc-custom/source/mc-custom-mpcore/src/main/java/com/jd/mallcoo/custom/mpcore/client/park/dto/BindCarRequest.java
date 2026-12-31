package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-01-15
 */
public class BindCarRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户id
     */
    @JsonProperty("UID")
    private long userId;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
    /**
     *  0  标准， 1  港澳台
     */
    @JsonProperty("CarInputType")
    private int  carInputType;
    /**
     * 绑定时间
     */
    @JsonProperty("BindTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime bindTime;

    public LocalDateTime getBindTime() {
        return bindTime;
    }

    public void setBindTime(LocalDateTime bindTime) {
        this.bindTime = bindTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public int getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(int carInputType) {
        this.carInputType = carInputType;
    }
}
