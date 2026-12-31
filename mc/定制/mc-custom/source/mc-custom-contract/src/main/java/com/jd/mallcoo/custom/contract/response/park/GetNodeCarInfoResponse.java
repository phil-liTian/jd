package com.jd.mallcoo.custom.contract.response.park;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 根据通道获取当前车辆信息响应
 */
public class GetNodeCarInfoResponse {

    @JsonProperty("carPlateNum")
    private String carPlateNum;

    public GetNodeCarInfoResponse() {
    }

    public GetNodeCarInfoResponse(String carPlateNum) {
        this.carPlateNum = carPlateNum;
    }

    public String getCarPlateNum() {
        return carPlateNum;
    }

    public void setCarPlateNum(String carPlateNum) {
        this.carPlateNum = carPlateNum;
    }
}
