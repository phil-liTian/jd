package com.jd.mallcoo.custom.contract.dto.zhonghuan;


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
    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    private String  plateNo ;

    /**
     * AppointmentTime
     */
    @JsonProperty(value = "AppointmentTime")
    @ApiModelProperty(value = "截止时间",name = "AppointmentTime")
    private  LocalDateTime appointmentTime;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    @ApiModelProperty(value = "手机号",name = "Mobile")
    private  String mobile;
    /**
     * 用户id
     */
    @JsonProperty(value = "UserId")
    @ApiModelProperty(value = "用户id",name = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    @ApiModelProperty(value = "会员卡号",name = "CardNo")
    private  String cardNo;
    /**
     * 卡等级ID
     */
    @JsonProperty(value = "CardTypeId")
    @ApiModelProperty(value = "卡等级ID",name = "CardTypeId")
    private long cardTypeId;

    /**
     * 卡等级名称
     */
    @JsonProperty(value = "CardTypeTitle")
    @ApiModelProperty(value = "卡等级名称",name = "CardTypeTitle")
    private String cardTypeTitle;

    /**
     * 状态
     * 0：待入场
     * 1：已入场
     * 2：未入场
     * 3:已取消
     */
    @JsonProperty(value = "Status")
    @ApiModelProperty(value = "状态(0：待入场,1：已入场,2：未入场,3:已取消)",name = "Status")
    private int status;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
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

    public LocalDateTime getAppointmentTime() {
        return appointmentTime;
    }

    public void setAppointmentTime(LocalDateTime appointmentTime) {
        this.appointmentTime = appointmentTime;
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
