package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;


/**
 * 卡券 状态变更通知任务
 */
@Document(collection = "CouponUseStateNotifyTask")
public class CouponUseStateNotifyTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券ID
     */
    @Field("CVIID")
    private long cviid;

    /**
     * 变更类型
     */
    @Field("ChangeType")
    private int changeType;

    /**
     * 是否已压入队列（true：已压入，false：待压入）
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
     * 锁定时间
     */
    @Field("LockTime")
    private LocalDateTime lockTime;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public CouponUseStateNotifyTask() {
        this.isPressIn = false;
        this.isLock = false;
        this.createTime = LocalDateTime.now();
    }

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

    public long getCVIID() {
        return cviid;
    }

    public void setCVIID(long cviid) {
        this.cviid = cviid;
    }

    public int getChangeType() {
        return changeType;
    }

    public void setChangeType(int changeType) {
        this.changeType = changeType;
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

    public LocalDateTime getLockTime() {
        return lockTime;
    }

    public void setLockTime(LocalDateTime lockTime) {
        this.lockTime = lockTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
