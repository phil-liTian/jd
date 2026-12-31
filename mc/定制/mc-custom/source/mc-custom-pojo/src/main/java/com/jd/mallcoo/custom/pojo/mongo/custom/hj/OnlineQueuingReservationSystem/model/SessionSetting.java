package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalTime;
import java.util.UUID;

/**
 * 场次配置
 * 已废弃
 */
@Deprecated
public class SessionSetting {

    @Field(value = "SessionID")
    private String sessionID;//UUID
    /**
     * 场次开始时间
     */
    @Field(value = "StartTime")
    private LocalTime startTime;

    /**
     * 场次结束时间
     */
    @Field(value = "EndTime")
    private LocalTime endTime;

    @Field(value = "MaxReservation")
    private int maxReservation; // 默认最大预约人数


    public SessionSetting(LocalTime startTime, LocalTime endTime, int maxLimit) {
        this.sessionID = UUID.randomUUID().toString();
        this.startTime = startTime;
        this.endTime = endTime;
        this.maxReservation = maxLimit;
    }

    public SessionSetting() {
    }


    public String getSessionID() {
        return sessionID;
    }

    public void setSessionID(String sessionID) {
        this.sessionID = sessionID;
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

    public int getMaxReservation() {
        return maxReservation;
    }

    public void setMaxReservation(int maxReservation) {
        this.maxReservation = maxReservation;
    }
}