package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 绿能排行榜
 */
@Document(value = "EXTHJUserRank")
public class EXTHJUserRank extends BaseIDEntity {

    /**
     * 无mallId
     * 项目ID
     */
    @Field(value = "ActivityID")
    private String activityID;

    /**
     * OpenID
     */
    @Field(value = "OpenID")
    private String openID;

    /**
     * 累积能量值
     */
    @Field(value = "TotalValue")
    private long totalValue;

    /**
     * 剩余能量值
     */
    @Field(value = "RemainingValue")
    private long remainingValue;

    /**
     * 已使用能量值
     */
    @Field(value = "UsingValue")
    private long usingValue;

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public long getTotalValue() {
        return totalValue;
    }

    public void setTotalValue(long totalValue) {
        this.totalValue = totalValue;
    }

    public long getRemainingValue() {
        return remainingValue;
    }

    public void setRemainingValue(long remainingValue) {
        this.remainingValue = remainingValue;
    }

    public long getUsingValue() {
        return usingValue;
    }

    public void setUsingValue(long usingValue) {
        this.usingValue = usingValue;
    }
}
