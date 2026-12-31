package com.jd.mallcoo.settlement.pojo.taskz;

import java.time.LocalDateTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 券活动结算信息补全任务表
 */
@Document(collection = "CouponRuleInfoCompleteTask")
public class CouponRuleInfoCompleteTask {

    /**
     * 主键ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private long picmid;

    /**
     * 投放渠道ID（PutInChannel.ID）
     */
    @Field("PICID")
    private long picid;

    /**
     * 任务状态（TaskStatusEnum 枚举类型枚举）
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 任务执行描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 任务下次执行时间
     */
    @Field("NextExecTime")
    private LocalDateTime nextExecTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters
    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getPICMID() {
        return picmid;
    }

    public void setPICMID(long picmid) {
        this.picmid = picmid;
    }

    public long getPICID() {
        return picid;
    }

    public void setPICID(long picid) {
        this.picid = picid;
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

    public LocalDateTime getNextExecTime() {
        return nextExecTime;
    }

    public void setNextExecTime(LocalDateTime nextExecTime) {
        this.nextExecTime = nextExecTime;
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
}
