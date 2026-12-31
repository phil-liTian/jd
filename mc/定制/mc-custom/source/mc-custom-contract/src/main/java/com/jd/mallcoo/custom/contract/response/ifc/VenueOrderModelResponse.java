package com.jd.mallcoo.custom.contract.response.ifc;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class VenueOrderModelResponse {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID")
    private Long id;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "提交时间")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty(value = "场馆名称")
    private String venueTitle;

    @ApiModelProperty(value = "预约日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime appointmentDate;

    /**
     * 预约开始时间
     * endTime: 2000 20:00
     * startTime: 1730 17:30
     */
    @ApiModelProperty(value = "预约开始时间")
    private Long appointmentStartTime;

    /**
     * 预约结束时间
     * 1200 - 2000 —— {1500-1600} ——[1200-1500 —— 1600-2000]
     */
    @ApiModelProperty(value = "预约结束时间")
    private Long appointmentEndTime;

    //meetingEstimateRange

    @ApiModelProperty(value = "订单扣减积分")
    private Long bonus;

    /**
     * 订单状态: 待审核 已审核 已驳回 已取消
     * 0:待审核
     * 1:已审核(管理员审核通过)
     * 2:已驳回(管理员审核驳回)
     * 3:已取消
     */
    @ApiModelProperty(value = "订单状态: 待审核 已审核 已驳回 已取消")
    private Integer status;

    @ApiModelProperty(value = "订单审核备注")
    private String remark;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getVenueTitle() {
        return venueTitle;
    }

    public void setVenueTitle(String venueTitle) {
        this.venueTitle = venueTitle;
    }

    public LocalDateTime getAppointmentDate() {
        return appointmentDate;
    }

    public void setAppointmentDate(LocalDateTime appointmentDate) {
        this.appointmentDate = appointmentDate;
    }

    public Long getAppointmentStartTime() {
        return appointmentStartTime;
    }

    public void setAppointmentStartTime(Long appointmentStartTime) {
        this.appointmentStartTime = appointmentStartTime;
    }

    public Long getAppointmentEndTime() {
        return appointmentEndTime;
    }

    public void setAppointmentEndTime(Long appointmentEndTime) {
        this.appointmentEndTime = appointmentEndTime;
    }

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
