package com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.service;

public class HJLeaseSuccessNotify {
    private long mallID;
    private long userId;
    private String orderNo;

    /**
     * 1：标准租借；itemID
     * 2: 荟聚租借；deviceNo
     */
    private int leaseType;

    /**
     * 物品ID
     */
    private long itemID;

    /**
     * 设备编号
     */
    private String deviceNo;

    private String itemTitle;

    /**
     * 状态
     * 1：订单完结
     */
    private Integer status;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public int getLeaseType() {
        return leaseType;
    }

    public void setLeaseType(int leaseType) {
        this.leaseType = leaseType;
    }

    public long getItemID() {
        return itemID;
    }

    public void setItemID(long itemID) {
        this.itemID = itemID;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
