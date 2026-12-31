package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @Author penghaiqing3
 * @Date 2025/11/19 11:44
 * @Desc TODO
 */
public class ReservationOrderModel {
    /**
     * 预约单号
     * 系统生成的唯一预约编号
     */
    @ApiModelProperty(value = "预约单号")
    private String reservationNo;

    /**
     * 预约状态
     * 1：预约中 2:取消预约 3:已完成 4:已过期
     */
    @ApiModelProperty(value = "预约状态")
    private Integer status;

    /**
     * 预约状态描述
     * 对应预约状态的中文描述
     */
    @ApiModelProperty(value = "预约状态描述")
    private String statusDesc;

    /**
     * 预约日期
     * 格式：yyyy-MM-dd
     */
    @ApiModelProperty(value = "预约时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationDate;

    /**
     * 预约场次时间
     * 格式：HH:mm
     */
    @ApiModelProperty(value = "预约场次")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime reservationSession;

    /**
     * 预约人数
     */
    @ApiModelProperty(value = "预约人数")
    private Integer personCount;

    /**
     * 是否预约下午茶
     * true：已预约下午茶，false：未预约下午茶
     */
    @ApiModelProperty(value = "是否预约下午茶")
    private Boolean hasAfternoonTea;

    /**
     * 下午茶套餐信息
     * 当hasAfternoonTea为true时返回套餐详情
     */
    @ApiModelProperty(value = "下午茶套餐信息")
    private GetReservationDetailModel.AfternoonTeaPackageInfo afternoonTeaPackage;

    /**
     * 下单时间
     * 用户确认预约的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "下单时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime reservationTime;

    /**
     * 入场时间
     * 用户实际入场的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "入场时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime entryTime;

    /**
     * 出场时间
     * 用户实际离场的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "出场时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime leaveTime;

    /**
     * 消耗积分
     * 本次预约实际消耗的积分数量
     */
    @ApiModelProperty(value = "消耗积分")
    private Integer consumedPoints;


    public String getReservationNo() {
        return reservationNo;
    }

    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getStatusDesc() {
        switch (status)
        {
            case 1:
                return "预约中";
            case 2:
                return "取消预约";
            case 3:
                return "已完成";
            case 4:
                return "已过期";
        }
        return statusDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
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

    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    public GetReservationDetailModel.AfternoonTeaPackageInfo getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    public void setAfternoonTeaPackage(GetReservationDetailModel.AfternoonTeaPackageInfo afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
    }

    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    public LocalDateTime getLeaveTime() {
        return leaveTime;
    }

    public void setLeaveTime(LocalDateTime leaveTime) {
        this.leaveTime = leaveTime;
    }

    public Integer getConsumedPoints() {
        return consumedPoints;
    }

    public void setConsumedPoints(Integer consumedPoints) {
        this.consumedPoints = consumedPoints;
    }
}
