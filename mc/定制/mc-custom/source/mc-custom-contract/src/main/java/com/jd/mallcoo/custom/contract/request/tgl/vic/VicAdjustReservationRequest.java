package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalTime;

/**
 * 太古汇VIC调整预约信息请求
 * <p>
 * 用于调整已存在的预约记录信息，包括更换桌台、
 * 修改预约日期时间、调整人数等操作
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicAdjustReservationRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationId;

    @ApiModelProperty(value = "新桌台ID", example = "TABLE_002")
    private String newTableId;

    @ApiModelProperty(value = "新预约日期", example = "2025-10-16")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate newReservationDate;

    @ApiModelProperty(value = "新预约时间段", example = "16:00")
    private LocalTime newReservationSession;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;

    /**
     * 说明
     */
    @ApiModelProperty(value = "备注信息", example = "客户有特殊需求")
    private String remark;

    /**
     * 下午茶套餐ID
     */
    @ApiModelProperty(value = "下午茶套餐ID", example = "12121212asas")
    private String packageId;

    /**
     * 调整的下午茶份数
     */
    @ApiModelProperty(value = "调整的下午茶份数", example = "1")
    private int changePackageNum = 0;

    // Getter and Setter methods


    public int getChangePackageNum() {
        return changePackageNum;
    }

    public void setChangePackageNum(int changePackageNum) {
        this.changePackageNum = changePackageNum;
    }

    public String getPackageId() {
        return packageId;
    }

    public void setPackageId(String packageId) {
        this.packageId = packageId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getReservationId() {
        return reservationId;
    }

    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }

    public String getNewTableId() {
        return newTableId;
    }

    public void setNewTableId(String newTableId) {
        this.newTableId = newTableId;
    }

    public LocalDate getNewReservationDate() {
        return newReservationDate;
    }

    public void setNewReservationDate(LocalDate newReservationDate) {
        this.newReservationDate = newReservationDate;
    }

    public LocalTime getNewReservationSession() {
        return newReservationSession;
    }

    public void setNewReservationSession(LocalTime newReservationSession) {
        this.newReservationSession = newReservationSession;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}