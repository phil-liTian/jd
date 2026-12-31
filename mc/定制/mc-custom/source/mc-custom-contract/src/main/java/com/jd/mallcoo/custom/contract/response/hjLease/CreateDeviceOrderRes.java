package com.jd.mallcoo.custom.contract.response.hjLease;

public class CreateDeviceOrderRes {
    // 设备订单编号
    private String cabinetNo;
    // 设备订单编号
    private String orderNo;

    // 设备编号
    private String deviceNo;

    private String subDeviceNo;

    // 创建时间，格式 yyyyMMdd HH:mm:ss
    private String startTime;

    // 归还时间，格式 yyyyMMdd HH:mm:ss
    private String endTime;

    // 使用时长，分钟为单位，如果未归还，则为空
    private Integer useMinutes;

    //订单状态 1，使用中 2，已归还 9，异常订单
    private Integer orderStatus;

    //"租借地址"
    private String borrowAreaName;
    //归还地址
    private String returnAreaName;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getCabinetNo() {
        return cabinetNo;
    }

    public void setCabinetNo(String cabinetNo) {
        this.cabinetNo = cabinetNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getSubDeviceNo() {
        return subDeviceNo;
    }

    public void setSubDeviceNo(String subDeviceNo) {
        this.subDeviceNo = subDeviceNo;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public Integer getUseMinutes() {
        return useMinutes;
    }

    public void setUseMinutes(Integer useMinutes) {
        this.useMinutes = useMinutes;
    }

    public String getBorrowAreaName() {
        return borrowAreaName;
    }

    public void setBorrowAreaName(String borrowAreaName) {
        this.borrowAreaName = borrowAreaName;
    }

    public String getReturnAreaName() {
        return returnAreaName;
    }

    public void setReturnAreaName(String returnAreaName) {
        this.returnAreaName = returnAreaName;
    }
}
