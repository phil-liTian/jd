package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 *  通用 发放奖励任务表
 *  1、用于 定时任务 发放奖励
 *  2、用于 定时任务 归还奖励
 */
@Document(collection = "CurrentRewardSendTask")
public class CurrentRewardSendTask extends BaseIDEntity {

    /**
     * 订单ID（订单._id）
     * 记录ID（记录._id）
     */
    @Field(value = "SourceID")
    private long sourceID;

    /**
     * 订单No
     * 记录No 
     */
    @Field(value = "SourceNo")
    private String sourceNo;

    /**
     * 关联表名，待执行任务 源数据表
     */
    @Field(value = "SourceTable")
    private String sourceTable;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;

    /**
     * 类型 1|奖励发放 2|奖励退还
     */
    @Field("type")
    private int type;

    /**
     * 任务状态（TaskStatusEnum枚举）
     *     Waiting(1, "待执行"),
     *
     *     Executing(2, "执行中"),
     *
     *     Success(3, "执行成功"),
     *
     *     Fail(4, "执行失败");
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    public long getSourceID() {
        return sourceID;
    }

    public void setSourceID(long sourceID) {
        this.sourceID = sourceID;
    }

    public String getSourceNo() {
        return sourceNo;
    }

    public void setSourceNo(String sourceNo) {
        this.sourceNo = sourceNo;
    }

    public String getSourceTable() {
        return sourceTable;
    }

    public void setSourceTable(String sourceTable) {
        this.sourceTable = sourceTable;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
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
}
