package com.jd.mallcoo.pojo.taskz;

import com.jd.mallcoo.pojo.entity.SyncCoupon;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 发券后的券信息同步任务表
 */
@Document(collection = "SendCouponSyncTask")
public class SendCouponSyncTask {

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
     * 要同步的券实体集合
     */
    @Field("CouponList")
    private List<SyncCoupon> couponList;

    /**
     * 对应渠道（默认取第一张券的渠道）（PlatformType枚举）
     */
    @Field("PlatformType")
    private int platformType;

    /**
     * 访问入参
     */
    @Field("Request")
    private String request;

    /**
     * 访问出参
     */
    @Field("Response")
    private String response;

    /**
     * 任务执行次数
     */
    @Field("Count")
    private int count;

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
    public SendCouponSyncTask() {
        this.count = 0;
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

    public List<SyncCoupon> getCouponList() {
        return couponList;
    }

    public void setCouponList(List<SyncCoupon> couponList) {
        this.couponList = couponList;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public String getRequest() {
        return request;
    }

    public void setRequest(String request) {
        this.request = request;
    }

    public String getResponse() {
        return response;
    }

    public void setResponse(String response) {
        this.response = response;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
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

