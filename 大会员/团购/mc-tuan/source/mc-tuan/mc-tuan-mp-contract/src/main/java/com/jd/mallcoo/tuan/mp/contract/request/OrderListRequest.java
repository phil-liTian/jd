package com.jd.mallcoo.tuan.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

public class OrderListRequest {

    @Schema(description = "订单ID")
    private String orderId;

    @Schema(description = "活动ID")
    private String activityId;

    @Schema(description = "团购订单ID")
    private String gId;

    @Schema(description = "订单时间")
    private String oTime;

    @Schema(description = "商场id")
    private Long mallID;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getgId() {
        return gId;
    }

    public void setgId(String gId) {
        this.gId = gId;
    }

    public String getoTime() {
        return oTime;
    }

    public void setoTime(String oTime) {
        this.oTime = oTime;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }
}
