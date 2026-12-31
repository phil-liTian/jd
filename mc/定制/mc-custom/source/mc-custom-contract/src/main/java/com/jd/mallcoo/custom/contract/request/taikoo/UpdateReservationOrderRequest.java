package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 更新预约订单请求
 */
public class UpdateReservationOrderRequest{

    @ApiModelProperty(value = "订单号", required = true)
    private String orderId;

    @ApiModelProperty(value = "预约状态")
    private Integer dueStatus;

    @ApiModelProperty(value = "预约时间")
    private LocalDateTime dueTime;

    @ApiModelProperty(value = "桌位id")
    private Long deskId;

    @ApiModelProperty(value = "就餐人数")
    private Integer deskPeople;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public Integer getDueStatus() {
        return dueStatus;
    }

    public void setDueStatus(Integer dueStatus) {
        this.dueStatus = dueStatus;
    }

    public LocalDateTime getDueTime() {
        return dueTime;
    }

    public void setDueTime(LocalDateTime dueTime) {
        this.dueTime = dueTime;
    }

    public Long getDeskId() {
        return deskId;
    }

    public void setDeskId(Long deskId) {
        this.deskId = deskId;
    }

    public Integer getDeskPeople() {
        return deskPeople;
    }

    public void setDeskPeople(Integer deskPeople) {
        this.deskPeople = deskPeople;
    }
}