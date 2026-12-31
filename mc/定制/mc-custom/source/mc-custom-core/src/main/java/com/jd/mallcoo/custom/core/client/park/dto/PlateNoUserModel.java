package com.jd.mallcoo.custom.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-09-19
 */
public class PlateNoUserModel {

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
