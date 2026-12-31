package com.jd.mallcoo.custom.pojo.mongo.custom.unlicensed;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 停车记录实体
 * 
 * @author mallcoo
 */
@Document(collection = "HL_Unlicensed_ParkingRecord")
//@CompoundIndexes({
//    @CompoundIndex(name = "plateNumber_status_idx", def = "{'PlateNumber': 1, 'Status': 1}"),
//    @CompoundIndex(name = "userId_createTime_idx", def = "{'UserID': 1, 'CreateTime': -1}"),
//    @CompoundIndex(name = "status_createTime_idx", def = "{'Status': 1, 'CreateTime': -1}")
//})
public class ParkingRecord extends BaseIDEntity {

    /**
     * 虚拟车牌号
     */
    @Field("PlateNumber")
    private String plateNumber;

    /**
     * 通道标识
     */
    @Field("InChannelId")
    private String inChannelId;

    /**
     * 通道标识
     */
    @Field("OutChannelId")
    private String outChannelId;

    /**
     * 关联用户ID
     */
    @Field("OpenID")
    private String openId;

    /**
     * 停车状态：1-停车中，2-已缴费，3-已出场 【带有 outChannelId 的查询1.4接口，会抬杆】
     */
    @Field("Status")
    private Integer status;

    /**
     * 缴费记录ID
     */
    @Field("PaymentID")
    private String paymentId;


    /**
     * 入场时间
     */
    @Field("EntryTime")
    private LocalDateTime entryTime;

    /**
     * 出场时间 【带有 outChannelId 的查询1.4接口，会抬杆】 作为出场时间
     */
    @Field("ExitTime")
    private LocalDateTime exitTime;

    /**
     * 停车时长（分钟）
     */
    @Field("Duration")
    private Integer duration;

    /**
     * 停车费用
     */
    @Field("Fee")
    private BigDecimal fee;


    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    public String getPlateNumber() {
        return plateNumber;
    }

    public void setPlateNumber(String plateNumber) {
        this.plateNumber = plateNumber;
    }

    public String getInChannelId() {
        return inChannelId;
    }

    public void setInChannelId(String inChannelId) {
        this.inChannelId = inChannelId;
    }

    public String getOutChannelId() {
        return outChannelId;
    }

    public void setOutChannelId(String outChannelId) {
        this.outChannelId = outChannelId;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getPaymentId() {
        return paymentId;
    }

    public void setPaymentId(String paymentId) {
        this.paymentId = paymentId;
    }

    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    public LocalDateTime getExitTime() {
        return exitTime;
    }

    public void setExitTime(LocalDateTime exitTime) {
        this.exitTime = exitTime;
    }

    public Integer getDuration() {
        return duration;
    }

    public void setDuration(Integer duration) {
        this.duration = duration;
    }

    public BigDecimal getFee() {
        return fee;
    }

    public void setFee(BigDecimal fee) {
        this.fee = fee;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}