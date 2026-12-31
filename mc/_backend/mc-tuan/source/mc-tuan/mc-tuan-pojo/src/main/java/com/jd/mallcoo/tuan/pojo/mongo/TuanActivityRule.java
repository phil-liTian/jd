package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 营销活动规则
 */
@Document(collection = "TuanActivityRule")
public class TuanActivityRule extends IncBaseEntity {

    /**
     *
     */
    @Field("MallId")
    private long mallId;

    /**
     * 营销活动ID
     */
    @Field("ActivityId")
    private long activityId;

    /**
     * 活动分类
     */
    @Field("ActivityType")
    private Integer activityType;

    /**
     *
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 状态1正常，-1删除
     */
    @Field("Status")
    private Integer status;

    /**
     * 删除时间
     */
    @Field("DeleteTime")
    private LocalDateTime deleteTime;

    /**
     * 删除人ID
     */
    @Field("DeleteUserID")
    private long deleteUserId;

    /**
     * 删除人
     */
    @Field("Deleter")
    private String deleter;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public Integer getActivityType() {
        return activityType;
    }

    public void setActivityType(Integer activityType) {
        this.activityType = activityType;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getDeleteTime() {
        return deleteTime;
    }

    public void setDeleteTime(LocalDateTime deleteTime) {
        this.deleteTime = deleteTime;
    }

    public long getDeleteUserId() {
        return deleteUserId;
    }

    public void setDeleteUserId(long deleteUserId) {
        this.deleteUserId = deleteUserId;
    }

    public String getDeleter() {
        return deleter;
    }

    public void setDeleter(String deleter) {
        this.deleter = deleter;
    }
}