package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

public class CanUseNumberRes {


    /**
     * 当前最小使用单位的可用数量，例如：储物柜，单个柜门就是一个最小使用单位
     */
    @ApiModelProperty(value = "当前最小使用单位的可用数量")
    private int deviceCanUseNumber;

    /**
     * 设备名称，1 童车，2 雨伞，3 轮椅，4 寄存柜，5 湿巾机
     */
    @ApiModelProperty(value = "设备名称")
    private String deviceName;

    /**
     * 设备类型，1 童车，2 雨伞，3 轮椅，4 寄存柜，5 湿巾机
     */
    @ApiModelProperty(value = "设备类型")
    private int deviceType;

    public int getDeviceCanUseNumber() {
        return deviceCanUseNumber;
    }

    public void setDeviceCanUseNumber(int deviceCanUseNumber) {
        this.deviceCanUseNumber = deviceCanUseNumber;
    }

    public String getDeviceName() {
        return deviceName;
    }

    public void setDeviceName(String deviceName) {
        this.deviceName = deviceName;
    }

    public int getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(int deviceType) {
        this.deviceType = deviceType;
    }
}
