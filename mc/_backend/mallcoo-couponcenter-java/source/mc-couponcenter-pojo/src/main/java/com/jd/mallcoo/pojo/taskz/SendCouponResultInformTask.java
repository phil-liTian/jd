package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 异步发券结果通知任务表
 */
@Document(collection = "SendCouponResultInformTask")
public class SendCouponResultInformTask{

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 异步发券任务表主键ID（SendCouponTask.ID）
     */
    @Field("SCTID")
    private String sctid;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 操作渠道（CouponChangeChannelV2枚举）
     */
    @Field("ChangeChannel")
    private int changeChannel;

    /**
     * 是否已推入hangfire（true：已推入，false：待推入）
     */
    @Field("IsPressIn")
    private boolean isPressIn;

    /**
     * 是否已锁定（true：锁定，false：未锁定）
     * 注：任务执行时，会将此列置为true
     */
    @Field("IsLock")
    private boolean isLock;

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
     * 构造函数
     */
    public SendCouponResultInformTask() {
        this.isPressIn = false;
        this.isLock = false;
        this.createTime = LocalDateTime.now();
        this.updateTime = this.createTime;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getSCTID() {
        return sctid;
    }

    public void setSCTID(String sctid) {
        this.sctid = sctid;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public int getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        this.changeChannel = changeChannel;
    }

    public boolean getIsPressIn() {
        return isPressIn;
    }

    public void setIsPressIn(boolean isPressIn) {
        this.isPressIn = isPressIn;
    }

    public boolean getIsLock() {
        return isLock;
    }

    public void setIsLock(boolean isLock) {
        this.isLock = isLock;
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
