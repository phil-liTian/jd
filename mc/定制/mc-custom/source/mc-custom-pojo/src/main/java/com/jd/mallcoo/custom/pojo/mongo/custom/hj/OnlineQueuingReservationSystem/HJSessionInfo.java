package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.common.enums.hj.enums.SessionType;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalTime;
import java.util.List;

/**
 * 荟聚 场次信息表
 */
@Document(collection = "HJSessionInfo")
public class HJSessionInfo extends BaseMallIdEntity {

    /**
     * 场次编号
     */
    @Field(value = "SessionNo")
    private String sessionNo;

    /**
     * 关联活动ID
     */
    @Field(value = "ActivityId")
    private Long activityId;

    /**
     * 场次时间，示例"10:00 - 11:00"
     */
    @Field(value = "SessionTime")
    private String sessionTime;
    
    /**
     * 场次开始时间（只有时分秒）
     */
    @Field(value = "StartTime")
    private LocalTime startTime;
    
    /**
     * 场次结束时间（只有时分秒）
     */
    @Field(value = "EndTime")
    private LocalTime endTime;

    /**
     * 场次名额
     */
    @Field(value = "TotalQuota")
    private Integer totalQuota;

    /**
     * 场次剩余名额
     */
    @Field(value = "RemainingQuota")
    private Integer remainingQuota;

    /**
     * 场次类型
     * SessionType
     * workday:工作日
     * holiday:节假日
     * customDay:自定义日期
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;



    public String getSessionTime() {
        return sessionTime;
    }

    public void setSessionTime(String sessionTime) {
        this.sessionTime = sessionTime;
    }

    public Integer getTotalQuota() {
        return totalQuota;
    }

    public void setTotalQuota(Integer totalQuota) {
        this.totalQuota = totalQuota;
    }

    public Integer getRemainingQuota() {
        return remainingQuota;
    }

    public void setRemainingQuota(Integer remainingQuota) {
        this.remainingQuota = remainingQuota;
    }

    public String getSessionNo() {
        return sessionNo;
    }

    public void setSessionNo(String sessionNo) {
        this.sessionNo = sessionNo;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalTime startTime) {
        this.startTime = startTime;
    }

    public LocalTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalTime endTime) {
        this.endTime = endTime;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}