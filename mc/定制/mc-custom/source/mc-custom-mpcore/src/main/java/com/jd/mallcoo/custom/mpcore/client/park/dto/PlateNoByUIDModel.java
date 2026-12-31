package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
public class PlateNoByUIDModel {

    @JsonProperty("PlateNo")
    private String plateNo;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
