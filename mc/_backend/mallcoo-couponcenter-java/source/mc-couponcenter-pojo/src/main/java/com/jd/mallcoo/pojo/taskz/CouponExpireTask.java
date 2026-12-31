package com.jd.mallcoo.pojo.taskz;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 卡券过期任务表，将到了过期时间的卡券全部过期掉
 */
@Document(collection = "CouponExpireTask")
public class CouponExpireTask {

    /**
     * 主键
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 卡券ID
     */
    @Field("CVIID")
    private long cviid;

    /**
     * 发券业务ID
     */
    @Field("PICID")
    private long picid;

    /**
     * 卡券过期时间
     */
    @Field("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 执行次数
     */
    @Field("ExecuteCount")
    private int executeCount;

    /**
     * 卡券过期时间格式化（格式：yyyyMMdd），用作索引
     */
    @Field("OverdueTimeFormat")
    private int overdueTimeFormat;

    /**
     * 描述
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

    /**
     * 默认构造函数
     */
    public CouponExpireTask() {
        this.createTime = LocalDateTime.now();
    }

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getCVIID() {
        return cviid;
    }

    public void setCVIID(long cviid) {
        this.cviid = cviid;
    }

    public long getPICID() {
        return picid;
    }

    public void setPICID(long picid) {
        this.picid = picid;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public int getExecuteCount() {
        return executeCount;
    }

    public void setExecuteCount(int executeCount) {
        this.executeCount = executeCount;
    }

    public int getOverdueTimeFormat() {
        return overdueTimeFormat;
    }

    public void setOverdueTimeFormat(int overdueTimeFormat) {
        this.overdueTimeFormat = overdueTimeFormat;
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
