package com.jd.mallcoo.custom.mp.contract.response.ifc;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

public class VenueOrderModelResponse {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID")
    @ExcelIgnore
    private Long id;
    /**
     * 记录编号
     */
    @ApiModelProperty(value = "记录编号")
    @ExcelProperty("订单编号")
    private String recordNo;

    /**
     * 场馆编号
     */
    @ApiModelProperty(value = "场馆编号")
    @ExcelProperty("场馆编号")
    private String venueNo;

    /**
     * 场馆ID
     */
    @ApiModelProperty(value = "场馆ID")
    @ExcelIgnore
    private Long venueID;

    @ApiModelProperty(value = "场馆名称")
    @ExcelProperty("场馆名称")
    private String venueTitle;

    /**
     * UID
     */
    @ApiModelProperty(value = "UserID")
    @ExcelProperty("用户ID")
    private Long userID;

    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    @ExcelProperty("用户卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty("用户手机号")
    private String mobile;

    /**
     * 扣减积分
     */
    @ApiModelProperty(value = "扣减积分")
    @ExcelProperty("使用积分")
    private Long bonus;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间")
    @ExcelIgnore
    private LocalDateTime createTime;


    @ApiModelProperty(value = "预约日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime appointmentDate;
    @ExcelProperty("预约日期")
    private String appointmentDateStr;

    /**
     * 预约开始时间
     * endTime: 2000 20:00
     * startTime: 1730 17:30
     */
    @ApiModelProperty(value = "预约开始时间")
    @ExcelIgnore
    private Long appointmentStartTime;

    /**
     * 预约结束时间
     * 1200 - 2000 —— {1500-1600} ——[1200-1500 —— 1600-2000]
     */
    @ApiModelProperty(value = "预约结束时间")
    @ExcelIgnore
    private Long appointmentEndTime;


    //meetingEstimateRange


    /**
     * 订单状态: 待审核 已审核 已驳回 已取消
     * 0:待审核
     * 1:已审核(管理员审核通过)
     * 2:已驳回(管理员审核驳回)
     * 3:已取消
     */
    @ApiModelProperty(value = "订单状态: 待审核 已审核 已驳回 已取消")
    @ExcelIgnore
    private Integer status;
    @ExcelProperty("订单状态")
    private String statusStr;

    @ApiModelProperty(value = "订单审核备注")
    @ExcelProperty("订单审核备注")
    private String remark;


    /**
     * 记录更新者id
     */
    @ApiModelProperty("UpdatorID")
    @ExcelIgnore
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @ApiModelProperty("Updator")
    @ExcelIgnore
    private String updator;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "更新时间")
    @ExcelIgnore
    private LocalDateTime updateTime;


    public String getAppointmentDateStr() {
        return appointmentDateStr;
    }

    public void setAppointmentDateStr(String appointmentDateStr) {
        this.appointmentDateStr = appointmentDateStr;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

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

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getVenueNo() {
        return venueNo;
    }

    public void setVenueNo(String venueNo) {
        this.venueNo = venueNo;
    }

    public Long getVenueID() {
        return venueID;
    }

    public void setVenueID(Long venueID) {
        this.venueID = venueID;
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
        String statusStr = "";
        if(status != null){
            switch(status){
                case 0:
                    statusStr = "待审核";
                    break;
                case 1:
                    statusStr = "已审核";
                    break;
                case 2:
                    statusStr = "已驳回";
                    break;
                case 3:
                    statusStr = "已取消";
                    break;
                default:
                    break;
            }
        }
        this.statusStr = statusStr;
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
