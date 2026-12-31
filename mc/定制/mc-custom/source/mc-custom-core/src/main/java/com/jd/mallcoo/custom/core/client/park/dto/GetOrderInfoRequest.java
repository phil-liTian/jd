package com.jd.mallcoo.custom.core.client.park.dto;

public class GetOrderInfoRequest {
    private Long mallID;
    private Long orderID;
    private Long uID;
    private String orderTradeNo;
    private String uUID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    public Long getuID() {
        return uID;
    }

    public void setuID(Long uID) {
        this.uID = uID;
    }

    public String getOrderTradeNo() {
        return orderTradeNo;
    }

    public void setOrderTradeNo(String orderTradeNo) {
        this.orderTradeNo = orderTradeNo;
    }

    public String getuUID() {
        return uUID;
    }

    public void setuUID(String uUID) {
        this.uUID = uUID;
    }
}
