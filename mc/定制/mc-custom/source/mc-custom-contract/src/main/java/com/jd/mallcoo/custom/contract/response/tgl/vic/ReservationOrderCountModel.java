package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;


public class ReservationOrderCountModel {
    /**
     * 总单量
     */
    @ApiModelProperty(value = "总单量")
    private Integer totalOrderCount;

    /**
     * 未到店
     */
    @ApiModelProperty(value = "未到店")
    private Integer notArrivedCount;

    /**
     * 已到店
     */
    @ApiModelProperty(value = "已到店")
    private Integer arrivedCount;

    /**
     * 已取消
     */
    @ApiModelProperty(value = "已取消")
    private Integer cancelledCount;

    /**
     * 已过期
     */
    @ApiModelProperty(value = "已过期")
    private Integer expiredCount;


    public Integer getTotalOrderCount() {
        return totalOrderCount;
    }

    public void setTotalOrderCount(Integer totalOrderCount) {
        this.totalOrderCount = totalOrderCount;
    }

    public Integer getNotArrivedCount() {
        return notArrivedCount;
    }

    public void setNotArrivedCount(Integer notArrivedCount) {
        this.notArrivedCount = notArrivedCount;
    }

    public Integer getArrivedCount() {
        return arrivedCount;
    }

    public void setArrivedCount(Integer arrivedCount) {
        this.arrivedCount = arrivedCount;
    }

    public Integer getCancelledCount() {
        return cancelledCount;
    }

    public void setCancelledCount(Integer cancelledCount) {
        this.cancelledCount = cancelledCount;
    }

    public Integer getExpiredCount() {
        return expiredCount;
    }

    public void setExpiredCount(Integer expiredCount) {
        this.expiredCount = expiredCount;
    }
}
