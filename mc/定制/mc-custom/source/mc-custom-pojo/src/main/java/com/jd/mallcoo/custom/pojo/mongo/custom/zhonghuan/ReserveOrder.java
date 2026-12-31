package com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
@Document(collection = "ZhHReserveOrder")
public class ReserveOrder extends BaseIDEntity {

    /**
     * 订单No
     */
    @Field(value = "OrderNo")
    private  String orderNo;
    /**
     * 停车场编码
     */
    @Field(value = "ParkCode")
    private  String parkCode;
    /**
     * 停车场名称
     */
    @Field(value = "ParkName")
    private String parkName;

    /**
     * 车牌号
     */
    @Field(value = "PlateNo")
    private String  plateNo ;

    /**
     * 入场时间
     */
    @Field(value = "EnterTime")
    private LocalDateTime enterTime;

    /**
     * AppointmentTime
     */
    @Field(value = "AppointmentTime")
    private  LocalDateTime appointmentTime;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private  String mobile;
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private  String cardNo;
    /**
     * 卡等级ID
     */
    @Field(value = "CardTypeId")
    private long cardTypeId;

    /**
     * 卡等级名称
     */
    @Field(value = "CardTypeTitle")
    private String cardTypeTitle;

    /**
     * 状态
     * 0：待入场
     * 1：已入场
     * 2：未入场
     * 3:已取消
     */
    @Field(value = "Status")
    private int status;

    /**
     *Logs
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    public LocalDateTime getAppointmentTime() {
        return appointmentTime;
    }

    public void setAppointmentTime(LocalDateTime appointmentTime) {
        this.appointmentTime = appointmentTime;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }
    public String getParkCode() {
        return parkCode;
    }

    public void setParkCode(String parkCode) {
        this.parkCode = parkCode;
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
