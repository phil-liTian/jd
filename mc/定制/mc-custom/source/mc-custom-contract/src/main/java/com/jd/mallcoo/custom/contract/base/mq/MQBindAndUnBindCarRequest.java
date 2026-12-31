package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-19
 * 绑定和解绑事件推送
 */
public class MQBindAndUnBindCarRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 事件发生时间点
     */
    @JsonProperty("Time")
    private String time;

    /**
     * uid
     */
    @JsonProperty("UID")
    private long userId ;

    /**
     *  1|车牌绑定，2|车牌解绑
     */
    @JsonProperty("Action")
    private int action;

    /**
     * 0 | 普通 ，1|纯电 ，2|混动
     */
    @JsonProperty("CarType")
    private int carType;
    /**
     *  0  标准， 1  港澳台
     */
    @JsonProperty("CarInputType")
    private int  carInputType;

    public int getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(int carInputType) {
        this.carInputType = carInputType;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public LocalDateTime getTime() {
            return DateTimeUtil.getLocalDateTimeFromStr(this.time.replace("T", " ").replace("+08:00", "").replaceAll("\\.\\d+", ""), "yyyy-MM-dd HH:mm:ss");
    }

    public void setTime(String time) {
        this.time = time;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getAction() {
        return action;
    }

    public void setAction(int action) {
        this.action = action;
    }

    public int getCarType() {
        return carType;
    }

    public void setCarType(int carType) {
        this.carType = carType;
    }
}
