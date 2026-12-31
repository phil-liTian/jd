package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;


public class LeaseOrderNotifyRequest extends BaseMallIDRequest {
    // 设备订单编号
    private String orderNo;

    // 设备编号
    private String deviceNo;

    // 创建时间，格式 yyyyMMdd HH:mm:ss
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String startTime;

    // 归还时间，格式 yyyyMMdd HH:mm:ss
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private String endTime;

    // 使用时长，分钟为单位，如果未归还，则为空
    private Integer useMinutes;

    //归还地址
    private String remandAddress;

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

    public String getRemandAddress() {
        return remandAddress;
    }

    public void setRemandAddress(String remandAddress) {
        this.remandAddress = remandAddress;
    }
}
