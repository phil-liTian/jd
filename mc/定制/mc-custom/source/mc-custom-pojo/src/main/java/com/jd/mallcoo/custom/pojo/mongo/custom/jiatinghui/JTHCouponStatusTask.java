package com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 发券记录
 * 券状态定时轮询任务表
 */
@Document(collection = "JTHCouponStatusTask")
public class JTHCouponStatusTask extends BaseIDEntity {

    /**
     * 记录编号（JTHSendCouponRecord.RecordNo）
     */
    @Field("RecordNo")
    private String recordNo;

    /**
     * 任务类型 1：发券  2：核销
     */
    @Field("TaskType")
    private int taskType;

    /**
     * 任务状态 0，待执行 1，执行中  2，执行成功
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     * 最大三次
     */
    @Field("Count")
    private int count;

    /**
     * 执行时间
     * 重复执行：执行时间小于当前时间 10s
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public int getTaskType() {
        return taskType;
    }

    public void setTaskType(int taskType) {
        this.taskType = taskType;
    }

    public int getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(int taskStatus) {
        this.taskStatus = taskStatus;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }
}
