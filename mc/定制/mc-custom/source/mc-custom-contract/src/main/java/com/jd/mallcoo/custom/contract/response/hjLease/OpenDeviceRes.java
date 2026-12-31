package com.jd.mallcoo.custom.contract.response.hjLease;


public class OpenDeviceRes {
    // 设备订单编号
    private String orderNo;

    //打开状态 0 ：开锁失败 1 ：开锁成功
    private Integer openStatus;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getOpenStatus() {
        return openStatus;
    }

    public void setOpenStatus(Integer openStatus) {
        this.openStatus = openStatus;
    }
}
