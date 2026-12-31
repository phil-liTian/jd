package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalTime;
import java.util.List;

/**
 * 荟聚 排号 配置
 */
@Document(collection = "HJQueueConfig")
public class HJQueueConfig extends BaseMallIdEntity {

    @Field(value = "OpenQueue")
    private Boolean openQueue;

    @Field(value = "ConfigNo")
    private String configNo;

    @Field(value = "MaxQueue")
    private int maxQueue;

    @Field(value = "QueueCount")
    private int queueCount;

    @Field(value = "EntryCount")
    private int entryCount;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    //region
    /**
     * 增加关联 场次信息
     * 场次库存
     * HJSessionInfo
     */
    @Field(value = "SessionID")
    private long sessionID;

    /**
     * 场次时间
     */
    @Field(value = "SessionTime")
    private String sessionTime;

    /**
     * 场次开始时间
     */
    @Field(value = "SessionStartTime")
    private LocalTime sessionStartTime;

    /**
     * 场次结束时间
     */
    @Field(value = "SessionEndTime")
    private LocalTime sessionEndTime;
    //endregion


    public LocalTime getSessionStartTime() {
        return sessionStartTime;
    }

    public void setSessionStartTime(LocalTime sessionStartTime) {
        this.sessionStartTime = sessionStartTime;
    }

    public LocalTime getSessionEndTime() {
        return sessionEndTime;
    }

    public void setSessionEndTime(LocalTime sessionEndTime) {
        this.sessionEndTime = sessionEndTime;
    }

    public String getSessionTime() {
        return sessionTime;
    }

    public void setSessionTime(String sessionTime) {
        this.sessionTime = sessionTime;
    }

    public long getSessionID() {
        return sessionID;
    }

    public void setSessionID(long sessionID) {
        this.sessionID = sessionID;
    }

    public int getEntryCount() {
        return entryCount;
    }

    public void setEntryCount(int entryCount) {
        this.entryCount = entryCount;
    }

    public Boolean getOpenQueue() {
        return openQueue;
    }

    public void setOpenQueue(Boolean openQueue) {
        this.openQueue = openQueue;
    }

    public int getQueueCount() {
        return queueCount;
    }

    public void setQueueCount(int queueCount) {
        this.queueCount = queueCount;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public int getMaxQueue() {
        return maxQueue;
    }

    public void setMaxQueue(int maxQueue) {
        this.maxQueue = maxQueue;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
