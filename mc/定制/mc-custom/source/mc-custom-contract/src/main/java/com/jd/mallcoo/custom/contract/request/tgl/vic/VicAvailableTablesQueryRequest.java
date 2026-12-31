package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalTime;

/**
 * 太古汇VIC查询可用预约桌台请求
 * <p>
 * 用于查询指定商场在指定日期和时间段内可用的VIC预约桌台，
 * 支持按桌台类型、容纳人数等条件进行筛选
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicAvailableTablesQueryRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约日期", required = true, example = "2025-10-15")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationDate;

    @ApiModelProperty(value = "预约场次", required = true, example = "14:00")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime reservationSession;
    @ApiModelProperty(value = "预约人数", required = true, example = "2")
    private Integer personCount;

    /**
     * 查询所有台桌
     */
    @ApiModelProperty(value = "查询所有台桌", required = false)
    private Boolean allTables;

    public Boolean getAllTables() {
        return allTables;
    }

    public void setAllTables(Boolean allTables) {
        this.allTables = allTables;
    }

    public LocalDate getReservationDate() {
        return reservationDate;
    }

    public void setReservationDate(LocalDate reservationDate) {
        this.reservationDate = reservationDate;
    }

    public LocalTime getReservationSession() {
        return reservationSession;
    }

    public void setReservationSession(LocalTime reservationSession) {
        this.reservationSession = reservationSession;
    }

    public Integer getPersonCount() {
        return personCount;
    }

    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }
}