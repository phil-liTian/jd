package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

public class OrderListResponse {
    @Schema(description = "活动ID")
    @JsonProperty("ActivityId")
    private String activityId;

    @Schema(description = "团购订单ID")
    @JsonProperty("GroupOrderId")
    private String groupOrderId;

    @Schema(description = "订单ID")
    @JsonProperty("OrderId")
    private String orderId;

    @Schema(description = "团购列表信息")
    @JsonProperty("TuanList")
    private List<TuanOfferDto> tuanList;

    @Schema(description = "创建开始时间")
    @JsonProperty("CreateTimeStart")
    private String createTimeStart;

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getGroupOrderId() {
        return groupOrderId;
    }

    public void setGroupOrderId(String groupOrderId) {
        this.groupOrderId = groupOrderId;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public List<TuanOfferDto> getTuanList() {
        return tuanList;
    }

    public void setTuanList(List<TuanOfferDto> tuanList) {
        this.tuanList = tuanList;
    }

    public String getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(String createTimeStart) {
        this.createTimeStart = createTimeStart;
    }
}
