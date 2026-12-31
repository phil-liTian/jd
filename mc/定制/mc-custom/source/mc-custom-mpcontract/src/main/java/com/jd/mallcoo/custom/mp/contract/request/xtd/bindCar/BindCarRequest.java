package com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-01-15
 */
public class BindCarRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
    /**
     * 车牌输入类别  0  标准， 1  港澳台支持
     */
    @JsonProperty("CarInputType")
    private  Integer carInputType;

    public Integer getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(Integer carInputType) {
        this.carInputType = carInputType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
