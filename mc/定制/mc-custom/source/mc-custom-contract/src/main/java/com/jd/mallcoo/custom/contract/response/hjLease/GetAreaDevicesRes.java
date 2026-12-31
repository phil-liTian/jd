package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

public class GetAreaDevicesRes {
    /**
     * 区域编号
     */
    @ApiModelProperty(value = "区域编号")
    private String areaNo;

    /**
     * 区域名称
     */
    @ApiModelProperty(value = "区域名称")
    private String areaName;

    /**
     * 区域地址
     */
    @ApiModelProperty(value = "区域地址")
    private String areaAddress;

    /**
     * 当前区域的设备数量
     */
    @ApiModelProperty(value = "当前区域的设备数量")
    private int deviceNumber;

    /**
     * 当前区域的可租借的设备数量
     */
    @ApiModelProperty(value = "当前区域的可租借的设备数量")
    private int deviceAvailableNumber;

    /**
     * 当前区域的可还的设备数量
     */
    @ApiModelProperty(value = "当前区域的可还的设备数量")
    private int deviceReturnNumber;

    public String getAreaNo() {
        return areaNo;
    }

    public void setAreaNo(String areaNo) {
        this.areaNo = areaNo;
    }

    public String getAreaName() {
        return areaName;
    }

    public void setAreaName(String areaName) {
        this.areaName = areaName;
    }

    public String getAreaAddress() {
        return areaAddress;
    }

    public void setAreaAddress(String areaAddress) {
        this.areaAddress = areaAddress;
    }

    public int getDeviceNumber() {
        return deviceNumber;
    }

    public void setDeviceNumber(int deviceNumber) {
        this.deviceNumber = deviceNumber;
    }

    public int getDeviceAvailableNumber() {
        return deviceAvailableNumber;
    }

    public void setDeviceAvailableNumber(int deviceAvailableNumber) {
        this.deviceAvailableNumber = deviceAvailableNumber;
    }

    public int getDeviceReturnNumber() {
        return deviceReturnNumber;
    }

    public void setDeviceReturnNumber(int deviceReturnNumber) {
        this.deviceReturnNumber = deviceReturnNumber;
    }
}
