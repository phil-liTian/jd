package com.jd.mallcoo.pojo.taskz;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 卡券用户信息补全任务
 */
@Document(collection = "CouponUserComplementTask")
public class CouponUserComplementTask {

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
     * 卡券ID（券中心的券ID（CardVoucherInfo.ID））
     */
    @Field("CVIID")
    private long cviid;

    /**
     * 执行次数
     */
    @Field("ExecuteCount")
    private int executeCount;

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
    public CouponUserComplementTask() {
        this.createTime = LocalDateTime.now();
    }

    public CouponUserComplementTask(long mallID, long cviid) {
        this();
        this.mallID = mallID;
        this.cviid = cviid;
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

    public int getExecuteCount() {
        return executeCount;
    }

    public void setExecuteCount(int executeCount) {
        this.executeCount = executeCount;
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
