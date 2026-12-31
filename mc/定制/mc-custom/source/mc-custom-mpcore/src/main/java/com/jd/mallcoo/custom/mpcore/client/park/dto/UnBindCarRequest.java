package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
public class UnBindCarRequest {
    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户id
     */
    @JsonProperty("UID")
    private long userId;
    /**
     *车牌号
     */
    @JsonProperty("PlateNo")
    private  String plateNo;

    /**
     *  0  标准， 1  港澳台
     */
    @JsonProperty("CarInputType")
    private int  carInputType;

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
