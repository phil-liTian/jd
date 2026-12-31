package com.jd.mallcoo.pojo.taskz;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;


/**
 * 各渠道券模板变更通知任务表
 */
@Document(collection = "RuleChangeNotifyTask")
public class RuleChangeNotifyTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券平台类别（PlatformType枚举）
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 卡券券模板ID（各券模块自己的ID）
     */
    @Field("PlatformID")
    private long platformID;

    /**
     * 卡券模板编号（各券模块自己的编号）
     */
    @Field("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 1：待执行，2：执行成功，3：执行失败
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 备注
     */
    @Field("Desc")
    private String desc;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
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

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public long getPlatformID() {
        return this.platformID;
    }

    public void setPlatformID(long platformID) {
        this.platformID = platformID;
    }

    public String getPlatformRuleNo() {
        return platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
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
