package com.jd.mallcoo.custom.contract.response.hjLease;

public class GetAreaListResponse {
    private String areaNo; // 区域编号
    private String areaName; // 区域名称
    private Integer deviceNumber; // 当前区域的设备数量
    private Integer deviceAvailableNumber; // 当前区域的可租借的设备数量
    private Integer deviceReturnNumber; // 当前区域的可还的设备数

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

    public Integer getDeviceNumber() {
        return deviceNumber;
    }

    public void setDeviceNumber(Integer deviceNumber) {
        this.deviceNumber = deviceNumber;
    }

    public Integer getDeviceAvailableNumber() {
        return deviceAvailableNumber;
    }

    public void setDeviceAvailableNumber(Integer deviceAvailableNumber) {
        this.deviceAvailableNumber = deviceAvailableNumber;
    }

    public Integer getDeviceReturnNumber() {
        return deviceReturnNumber;
    }

    public void setDeviceReturnNumber(Integer deviceReturnNumber) {
        this.deviceReturnNumber = deviceReturnNumber;
    }
}
