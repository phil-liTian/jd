package com.jd.mallcoo.custom.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-03-20
 */
public class ChangeBindCarRequest extends BaseMallIDRequest {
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
