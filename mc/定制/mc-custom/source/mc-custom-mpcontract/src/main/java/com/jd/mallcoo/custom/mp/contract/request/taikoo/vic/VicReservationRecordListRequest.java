package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import net.sf.cglib.core.Local;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约记录查询请求
 */
public class VicReservationRecordListRequest extends BasePageRequest {
    /**
     * 预约手机号
     */
    @ApiModelProperty(value = "预约手机号")
    private String mobile;

    /**
     * 预约方式（1:线上预约, 2:客服台预约）
     */
    @ApiModelProperty(value = "预约方式（1:线上预约, 2:客服台预约）")
    private Integer reservationType;

    /**
     * 预约类型（1:提前预约, 2:临时入场）
     */
    @ApiModelProperty(value = "预约类型（1:提前预约, 2:临时入场）")
    private Integer reservationCategory;

    /**
     * 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）
     */
    @ApiModelProperty(value = "预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）")
    private Integer status;

    /**
     * 是否出餐（0: 未出餐, 1: 已出餐）
     */
    @ApiModelProperty(value = "是否出餐（0: 未出餐, 1: 已出餐）")
    private Integer isServed;

    /**
     * 预约开始日期
     */
    @ApiModelProperty(value = "预约开始日期")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationStartDate;

    /**
     * 预约结束日期
     */
    @ApiModelProperty(value = "预约结束日期")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationEndDate;


    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getReservationType() {
        return reservationType;
    }

    public void setReservationType(Integer reservationType) {
        this.reservationType = reservationType;
    }

    public Integer getReservationCategory() {
        return reservationCategory;
    }

    public void setReservationCategory(Integer reservationCategory) {
        this.reservationCategory = reservationCategory;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getIsServed() {
        return isServed;
    }

    public void setIsServed(Integer isServed) {
        this.isServed = isServed;
    }

    public LocalDate getReservationStartDate() {
        return reservationStartDate;
    }

    public void setReservationStartDate(LocalDate reservationStartDate) {
        this.reservationStartDate = reservationStartDate;
    }

    public LocalDate getReservationEndDate() {
        return reservationEndDate;
    }

    public void setReservationEndDate(LocalDate reservationEndDate) {
        this.reservationEndDate = reservationEndDate;
    }
}