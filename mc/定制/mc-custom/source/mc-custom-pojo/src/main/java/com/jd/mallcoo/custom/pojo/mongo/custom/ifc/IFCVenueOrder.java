package com.jd.mallcoo.custom.pojo.mongo.custom.ifc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "IFCVenueOrder")
public class IFCVenueOrder extends BaseIDEntity {
    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * UID
     */
    @Field(value = "UserID")
    private Long userID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 场馆编号
     */
    @Field(value = "VenueTitle")
    private String venueTitle;

    /**
     * 场馆编号
     */
    @Field(value = "VenueNo")
    private String venueNo;

    /**
     * 场馆ID
     */
    @Field(value = "VenueID")
    private Long venueID;

    /**
     * 预约日期
     */
    @Field("AppointmentDate")
    private LocalDateTime appointmentDate;

    /**
     * 预约开始时间
     * endTime: 2000 20:00
     * startTime: 1730 17:30
     */
    @Field(value = "AppointmentStartTime")
    private Long appointmentStartTime;

    /**
     * 预约结束时间
     * 1200 - 2000 —— {1500-1600} ——[1200-1500 —— 1600-2000]
     */
    @Field(value = "AppointmentEndTime")
    private Long appointmentEndTime;


   //meetingEstimateRange

    /**
     * 扣减积分
     */
    @Field(value = "Bonus")
    private Long bonus;

    /**
     * 订单状态: 待审核 已审核 已驳回 已取消
     * 0:待审核
     * 1:已审核(管理员审核通过)
     * 2:已驳回(管理员审核驳回)
     * 3:已取消
     */
    @Field(value = "Status")
    private int status;

    /**
     * 备注
     */
    @Field(value = "Remark")
    private String remark;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;


    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;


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

    public String getVenueTitle() {
        return venueTitle;
    }

    public void setVenueTitle(String venueTitle) {
        this.venueTitle = venueTitle;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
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
