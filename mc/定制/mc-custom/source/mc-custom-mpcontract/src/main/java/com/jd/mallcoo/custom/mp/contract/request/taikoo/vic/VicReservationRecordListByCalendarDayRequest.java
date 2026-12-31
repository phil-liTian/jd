package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 16:53
 * @Desc TODO
 */
public class VicReservationRecordListByCalendarDayRequest extends BaseMallIDRequest {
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
     * 预约日期
     */
    @ApiModelProperty(value = "预约日期")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate calendarDay;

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

    public LocalDate getCalendarDay() {
        return calendarDay;
    }

    public void setCalendarDay(LocalDate calendarDay) {
        this.calendarDay = calendarDay;
    }
}
