package com.jd.mallcoo.custom.contract.response.hjLease;

public class GetDeviceStatusRes {
    // 设备编号
    private String deviceNo;
    // 使用状态 0:未使用 1：使用中
    private String useStatus;
    // 打开状态 0：关闭中 1：打开中(当设备故障中)
    private String openStatus;
    // 设备电量
    private String battery;
    // 设备图片
    private String photo;
    // 设备类型 1 车，2 雨伞，3 轮椅，4 柜子，5 纸巾机
    private String deviceType;
    //当前最小使用单位的可用数量,例如：储物柜 ，单个柜门就是一个最小使用单位
    private Integer deviceCanUseNumber;
    //当前最小使用单位的总数量
    private Integer deviceTotalNumber;
    //如果是储物柜设备 ，会返回大柜个数
    private Integer largeCount;
    private Integer largeCountCanUse;
    //如果是储物柜设备 ，会返回中柜个数
    private Integer mediumCount;
    private Integer mediumCountCanUse;
    //如果是储物柜设备 ，会返回小柜个数
    private Integer smallCount;
    private Integer smallCountCanUse;
    //设备投放区域
    private String areaNo;
    //设备投放区域
    private String areaName;

    public Integer getLargeCountCanUse() {
        return largeCountCanUse;
    }

    public void setLargeCountCanUse(Integer largeCountCanUse) {
        this.largeCountCanUse = largeCountCanUse;
    }

    public Integer getMediumCountCanUse() {
        return mediumCountCanUse;
    }

    public void setMediumCountCanUse(Integer mediumCountCanUse) {
        this.mediumCountCanUse = mediumCountCanUse;
    }

    public Integer getSmallCountCanUse() {
        return smallCountCanUse;
    }

    public void setSmallCountCanUse(Integer smallCountCanUse) {
        this.smallCountCanUse = smallCountCanUse;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getUseStatus() {
        return useStatus;
    }

    public void setUseStatus(String useStatus) {
        this.useStatus = useStatus;
    }

    public String getOpenStatus() {
        return openStatus;
    }

    public void setOpenStatus(String openStatus) {
        this.openStatus = openStatus;
    }

    public String getBattery() {
        return battery;
    }

    public void setBattery(String battery) {
        this.battery = battery;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(String deviceType) {
        this.deviceType = deviceType;
    }

    public Integer getDeviceCanUseNumber() {
        return deviceCanUseNumber;
    }

    public void setDeviceCanUseNumber(Integer deviceCanUseNumber) {
        this.deviceCanUseNumber = deviceCanUseNumber;
    }

    public Integer getLargeCount() {
        return largeCount;
    }

    public void setLargeCount(Integer largeCount) {
        this.largeCount = largeCount;
    }

    public Integer getMediumCount() {
        return mediumCount;
    }

    public void setMediumCount(Integer mediumCount) {
        this.mediumCount = mediumCount;
    }

    public Integer getSmallCount() {
        return smallCount;
    }

    public void setSmallCount(Integer smallCount) {
        this.smallCount = smallCount;
    }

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

    public Integer getDeviceTotalNumber() {
        return deviceTotalNumber;
    }

    public void setDeviceTotalNumber(Integer deviceTotalNumber) {
        this.deviceTotalNumber = deviceTotalNumber;
    }
}
