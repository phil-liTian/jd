package com.jd.mallcoo.custom.mp.contract.dto.zhonghuan;


import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
public class ReserveOrderDto {
    /**
     * 订单No
     */
    @JsonProperty(value = "OrderNo")
    private  String orderNo;

    @JsonProperty(value = "Id")
    @ApiModelProperty(value = "订单ID",name = "Id")
    private long  id;
    /**
     * 停车场名称
     */
    @JsonProperty(value = "ParkName")
    @ApiModelProperty(value = "停车场名称",name = "ParkName")
    private String parkName;

    /**
     * 车牌号
     */
    @JsonProperty(value = "PlateNo")
    private String  plateNo ;

    /**
     * AppointmentTime
     */
    @JsonProperty(value = "AppointmentTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime appointmentTime;
    /**
     * 入场时间
     */
    @JsonProperty(value = "EnterTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime enterTime;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private  String mobile;
    /**
     * 用户id
     */
    @JsonProperty(value = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private  String cardNo;
    /**
     * 卡等级ID
     */
    @JsonProperty(value = "CardTypeId")
    private long cardTypeId;

    /**
     * 卡等级名称
     */
    @JsonProperty(value = "CardTypeTitle")
    private String cardTypeTitle;

    /**
     * 状态
     * 0：待入场
     * 1：已入场
     * 2：未入场
     * 3:已取消
     */
    @JsonProperty(value = "Status")
    private int status;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("StatusName")
    private String statusName;

    public String getStatusName() {
        if(this.status==0){
            return "待入场";
        }else if(this.status==1){
            return "已入场";

        }else if(this.status==2){
            return "未入场";

        }else if(this.status==3){
            return "已取消";
        }else{
            return "--";
        }
    }

    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getAppointmentTime() {
        return appointmentTime;
    }

    public void setAppointmentTime(LocalDateTime appointmentTime) {
        this.appointmentTime = appointmentTime;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public LocalDateTime getEnterTime() {
        return enterTime;
    }

    public void setEnterTime(LocalDateTime enterTime) {
        this.enterTime = enterTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
